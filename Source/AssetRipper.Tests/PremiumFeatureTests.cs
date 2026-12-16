using AsmResolver.DotNet;
using AsmResolver.PE.DotNet.Metadata.Tables;
using AssetRipper.Export.Configuration;
using AssetRipper.Import.Structure.Assembly;
using AssetRipper.Import.Structure.Assembly.Managers;
using AssetRipper.Export.Modules.Shaders.Handlers;
using AssetRipper.Export.UnityProjects.Deduplication;
using AssetRipper.Export.UnityProjects.Project;
using AssetRipper.Export.UnityProjects.Shaders;
using AssetRipper.Processing;
using AssetRipper.IO.Files;
using AssetRipper.Processing.Configuration;
using AssetRipper.Primitives;
using AssetRipper.SourceGenerated.Extensions;
using AssetRipper.SourceGenerated.Extensions.Enums.Shader.SerializedShader;
using AssetRipper.SerializationLogic;
using AssetRipper.SourceGenerated.Subclasses.StaticBatchInfo;
using System.Buffers.Binary;
using System.Globalization;
using System.Text;

namespace AssetRipper.Tests;

public class PremiumFeatureTests
{
	[Test]
	public async Task DedupKeyIsStableForIdenticalContent()
	{
		byte[] first = [1, 2, 3, 4];
		byte[] second = [1, 2, 3, 4];

		string firstKey = AssetDeduplicationRegistry.ComputeKey(49, first);
		string secondKey = AssetDeduplicationRegistry.ComputeKey(49, second);

		await Assert.That(firstKey).IsEqualTo(secondKey);
		await Assert.That(firstKey.StartsWith("Legacy:49:", StringComparison.Ordinal)).IsTrue();
	}

	[Test]
	public async Task DedupKeyDiffersForDifferentContentOrClassId()
	{
		string original = AssetDeduplicationRegistry.ComputeKey(49, [1, 2, 3]);
		string differentContent = AssetDeduplicationRegistry.ComputeKey(49, [1, 2, 4]);
		string differentClass = AssetDeduplicationRegistry.ComputeKey(83, [1, 2, 3]);

		await Assert.That(original).IsNotEqualTo(differentContent);
		await Assert.That(original).IsNotEqualTo(differentClass);
	}

	[Test]
	public async Task StaticBatchInfoDefaultIsDetected()
	{
		IStaticBatchInfo info = new StaticBatchInfo();

		await Assert.That(info.IsDefault()).IsTrue();
	}

	[Test]
	public async Task StaticBatchInfoInitializeStoresContiguousRange()
	{
		IStaticBatchInfo info = new StaticBatchInfo();

		info.Initialize([2, 3, 4]);

		await Assert.That(info.FirstSubMesh).IsEqualTo((ushort)2);
		await Assert.That(info.SubMeshCount).IsEqualTo((ushort)3);
		await Assert.That(info.IsDefault()).IsFalse();
	}

	[Test]
	public async Task StaticBatchInfoInitializeRejectsNonContiguousRange()
	{
		IStaticBatchInfo info = new StaticBatchInfo();

		await Assert.That(() => info.Initialize([2, 4])).Throws<Exception>();
	}

	[Test]
	public async Task GameObjectNameCleanerRemovesCloneAndNumericSuffixes()
	{
		await Assert.That(GameObjectNameCleaner.CleanName("BatchCube(Clone)")).IsEqualTo("BatchCube");
		await Assert.That(GameObjectNameCleaner.CleanName("BatchCube(1)")).IsEqualTo("BatchCube");
		await Assert.That(GameObjectNameCleaner.CleanName("  BatchCube(Clone)(2)  ")).IsEqualTo("BatchCube");
	}

	[Test]
	public async Task NewPremiumFeaturesAreDisabledByDefault()
	{
		ProcessingSettings settings = new();

		await Assert.That(settings.EnableStaticMeshSeparation).IsFalse();
		await Assert.That(settings.EnableAssetDeduplication).IsFalse();
	}

	[Test]
	public async Task ShaderDecompileFallbackWritesExplicitWarning()
	{
		StringBuilder stringBuilder = new();
		using StringWriter writer = new(stringBuilder, CultureInfo.InvariantCulture);

		DecompiledShaderTextExporter.WriteWarningHeader(writer);

		string output = stringBuilder.ToString();
		await Assert.That(output.Contains("Shader decompilation failed for this shader", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("dummy shader body", StringComparison.Ordinal)).IsTrue();
	}

	[Test]
	public async Task ComputeShaderSourceRequiresPragmaKernel()
	{
		const string valid = "#pragma kernel CSMain\n[numthreads(64,1,1)]\nvoid CSMain() {}";
		const string listing = "Program:\n  SubProgram:\n    blob: fecaadde\n";

		await Assert.That(ComputeShaderSourceExporter.IsValidSource(valid)).IsTrue();
		await Assert.That(ComputeShaderSourceExporter.IsValidSource(listing)).IsFalse();
		await Assert.That(ComputeShaderSourceExporter.IsValidSource("")).IsFalse();
		await Assert.That(ComputeShaderSourceExporter.IsValidSource(null)).IsFalse();
	}

	[Test]
	public async Task DedupKeySeparatesCategoriesAndDiscriminators()
	{
		byte[] content = [10, 20, 30, 40];

		string audio = AssetDeduplicationRegistry.ComputeKey("AudioClip", 83, content, "default|ogg");
		string video = AssetDeduplicationRegistry.ComputeKey("VideoClip", 329, content, "default|ogg");
		string audioWithDifferentImporter = AssetDeduplicationRegistry.ComputeKey("AudioClip", 83, content, "default|wav");
		string audioAgain = AssetDeduplicationRegistry.ComputeKey("AudioClip", 83, content, "default|ogg");

		await Assert.That(audio).IsNotEqualTo(video);
		await Assert.That(audio).IsNotEqualTo(audioWithDifferentImporter);
		await Assert.That(audio).IsEqualTo(audioAgain);
	}

	[Test]
	public async Task DedupKeyStartsWithCategoryAndClassId()
	{
		string key = AssetDeduplicationRegistry.ComputeKey("MovieTexture", 152, [1, 2, 3]);

		await Assert.That(key.StartsWith("MovieTexture:152:", StringComparison.Ordinal)).IsTrue();
	}

	[Test]
	public async Task DxilIsDetectedFromDxbcContainer()
	{
		byte[] container = CreateDxilContainer();

		await Assert.That(DxilHandler.IsDxil(container)).IsTrue();
		await Assert.That(DxilHandler.IsDxil(new byte[64])).IsFalse();
	}

	[Test]
	public async Task DxilDisassemblyRequiresWindowsDxc()
	{
		if (OperatingSystem.IsWindows())
		{
			return;
		}

		byte[] container = CreateDxilContainer();

		bool supported = DxilHandler.TryDisassemble(container, out string? _, out string? reason);

		await Assert.That(supported).IsFalse();
		await Assert.That(reason).IsNotNull();
		await Assert.That(reason).Contains("Windows-only");
	}

	[Test]
	public async Task ShaderClassifierDetectsTmpBitmapAndStencilUi()
	{
		UnityVersionProfile profile = UnityVersionProfile.Create(new UnityVersion(2022, 3), RenderPipelineKind.URP);
		ShaderCompatibilityClassifier classifier = new(profile, new MaterialShaderUsageAnalyzer());
		Dictionary<string, string> noTags = new(StringComparer.OrdinalIgnoreCase);

		Dictionary<string, SerializedPropertyType> bitmapProperties = new(StringComparer.OrdinalIgnoreCase)
		{
			["_FaceTex"] = SerializedPropertyType.Texture,
			["_Color"] = SerializedPropertyType.Color,
		};
		ShaderSemanticKind bitmap = classifier.Classify(
			"TextMeshPro/Bitmap", bitmapProperties, noTags, MaterialShaderUsage.TextMeshPro);

		Dictionary<string, SerializedPropertyType> uiProperties = new(StringComparer.OrdinalIgnoreCase)
		{
			["_MainTex"] = SerializedPropertyType.Texture,
			["_Stencil"] = SerializedPropertyType.Int,
			["_ClipRect"] = SerializedPropertyType.Vector,
		};
		ShaderSemanticKind ui = classifier.Classify("UI/White", uiProperties, noTags, MaterialShaderUsage.None);

		await Assert.That(bitmap).IsEqualTo(ShaderSemanticKind.TMPBitmap);
		await Assert.That(ui).IsEqualTo(ShaderSemanticKind.UGUI);
	}

	[Test]
	public async Task SemanticFogTemplateUsesSerializedPropertiesAndNoWhiteFallback()
	{
		UnityVersionProfile profile = UnityVersionProfile.Create(new UnityVersion(2022, 3));
		Dictionary<string, SerializedPropertyType> properties = new(StringComparer.OrdinalIgnoreCase)
		{
			["_Alpha"] = SerializedPropertyType.Float,
			["_FogSpeed"] = SerializedPropertyType.Float,
			["_FogSize"] = SerializedPropertyType.Float,
		};
		ShaderCompatibilityInput input = new(
			"Shader Graphs/Fog",
			ShaderSemanticKind.PropertyDrivenFog,
			profile,
			properties,
			new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase),
			MaterialShaderUsage.PropertyBlockDriven);
		StringBuilder stringBuilder = new();
		using StringWriter writer = new(stringBuilder, CultureInfo.InvariantCulture);

		new SemanticShaderTemplates(profile).Write(writer, 0, input);

		string output = stringBuilder.ToString();
		await Assert.That(output.Contains("Semantic template: PropertyDrivenFog", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("float _Alpha;", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("float _FogSpeed;", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("fixed4 color = ", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("ENDCG", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("return fixed4(1, 1, 1, 1)", StringComparison.Ordinal)).IsFalse();
	}

	[Test]
	public async Task SemanticTmpBitmapTemplateUsesChannelPackedAlpha()
	{
		UnityVersionProfile profile = UnityVersionProfile.Create(new UnityVersion(2022, 3), RenderPipelineKind.URP);
		Dictionary<string, SerializedPropertyType> properties = new(StringComparer.OrdinalIgnoreCase)
		{
			["_MainTex"] = SerializedPropertyType.Texture,
			["_Color"] = SerializedPropertyType.Color,
			["_OutLine"] = SerializedPropertyType.Color,
			["_Shadow"] = SerializedPropertyType.Color,
			["_ClipRect"] = SerializedPropertyType.Vector,
		};
		ShaderCompatibilityInput input = new(
			"TextMeshPro/Bitmap",
			ShaderSemanticKind.TMPBitmap,
			profile,
			properties,
			new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase),
			MaterialShaderUsage.TextMeshPro);
		StringBuilder stringBuilder = new();
		using StringWriter writer = new(stringBuilder, CultureInfo.InvariantCulture);

		new SemanticShaderTemplates(profile).Write(writer, 0, input);

		string output = stringBuilder.ToString();
		await Assert.That(output.Contains("fixed4 result = fixed4(atlas.r * color.rgb, atlas.r * atlas.a * color.a);", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("result *= i.color;", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("UNITY_UI_CLIP_RECT", StringComparison.Ordinal)).IsTrue();
	}

	[Test]
	public async Task SemanticTexturedTemplateSamplesMainTexture()
	{
		UnityVersionProfile profile = UnityVersionProfile.Create(new UnityVersion(2022, 3));
		Dictionary<string, SerializedPropertyType> properties = new(StringComparer.OrdinalIgnoreCase)
		{
			["_MainTex"] = SerializedPropertyType.Texture,
			["_Color"] = SerializedPropertyType.Color,
		};
		ShaderCompatibilityInput input = new(
			"Custom/HandPainted",
			ShaderSemanticKind.Textured,
			profile,
			properties,
			new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase),
			MaterialShaderUsage.None);
		StringBuilder stringBuilder = new();
		using StringWriter writer = new(stringBuilder, CultureInfo.InvariantCulture);

		new SemanticShaderTemplates(profile).Write(writer, 0, input);

		string output = stringBuilder.ToString();
		await Assert.That(output.Contains("sampler2D _MainTex;", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("fixed4 color = ", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("tex2D(_MainTex,", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("return fixed4(1, 1, 1, 1)", StringComparison.Ordinal)).IsFalse();
	}

	[Test]
	public async Task ShaderClassifierDetectsFullscreenEffectWithNonStandardTextureNames()
	{
		UnityVersionProfile profile = UnityVersionProfile.Create(new UnityVersion(2022, 3), RenderPipelineKind.URP);
		ShaderCompatibilityClassifier classifier = new(profile, new MaterialShaderUsageAnalyzer());
		Dictionary<string, SerializedPropertyType> properties = new(StringComparer.OrdinalIgnoreCase)
		{
			["_GlitchTex"] = SerializedPropertyType.Texture,
			["_MaskTex"] = SerializedPropertyType.Texture,
			["_Color"] = SerializedPropertyType.Color,
		};

		ShaderSemanticKind kind = classifier.Classify(
			"Shader Graphs/FS-Glitch",
			properties,
			new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase),
			MaterialShaderUsage.Fullscreen);

		await Assert.That(kind).IsEqualTo(ShaderSemanticKind.FullscreenDistortion);
	}

	[Test]
	public async Task SemanticFullscreenTemplateSamplesSourceAndDisturbanceTextures()
	{
		UnityVersionProfile profile = UnityVersionProfile.Create(new UnityVersion(2022, 3), RenderPipelineKind.URP);
		Dictionary<string, SerializedPropertyType> properties = new(StringComparer.OrdinalIgnoreCase)
		{
			["_GlitchTex"] = SerializedPropertyType.Texture,
			["_MaskTex"] = SerializedPropertyType.Texture,
			["_Color"] = SerializedPropertyType.Color,
		};
		ShaderCompatibilityInput input = new(
			"Shader Graphs/FS-Glitch",
			ShaderSemanticKind.FullscreenDistortion,
			profile,
			properties,
			new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase),
			MaterialShaderUsage.Fullscreen);
		StringBuilder stringBuilder = new();
		using StringWriter writer = new(stringBuilder, CultureInfo.InvariantCulture);

		new SemanticShaderTemplates(profile).Write(writer, 0, input);

		string output = stringBuilder.ToString();
		await Assert.That(output.Contains("sampler2D _GlitchTex;", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("tex2D(_GlitchTex,", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("sampler2D _MaskTex;", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("tex2D(_MaskTex,", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("return color * i.color;", StringComparison.Ordinal)).IsFalse();
	}

	[Test]
	public async Task SemanticUnknownTemplateStillSamplesArbitraryTexture()
	{
		UnityVersionProfile profile = UnityVersionProfile.Create(new UnityVersion(2022, 3));
		Dictionary<string, SerializedPropertyType> properties = new(StringComparer.OrdinalIgnoreCase)
		{
			["_CustomTex"] = SerializedPropertyType.Texture,
		};
		ShaderCompatibilityInput input = new(
			"Custom/Effect",
			ShaderSemanticKind.Unknown,
			profile,
			properties,
			new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase),
			MaterialShaderUsage.None);
		StringBuilder stringBuilder = new();
		using StringWriter writer = new(stringBuilder, CultureInfo.InvariantCulture);

		new SemanticShaderTemplates(profile).Write(writer, 0, input);

		string output = stringBuilder.ToString();
		await Assert.That(output.Contains("sampler2D _CustomTex;", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("tex2D(_CustomTex,", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("return color * i.color;", StringComparison.Ordinal)).IsFalse();
	}

	[Test]
	public async Task SemanticPassStateRewriterRestoresUiColorMaskAndStencilProperties()
	{
		UnityVersionProfile profile = UnityVersionProfile.Create(new UnityVersion(2022, 3), RenderPipelineKind.URP);
		Dictionary<string, SerializedPropertyType> properties = new(StringComparer.OrdinalIgnoreCase)
		{
			["_ColorMask"] = SerializedPropertyType.Float,
			["_Stencil"] = SerializedPropertyType.Float,
			["_StencilComp"] = SerializedPropertyType.Float,
			["_StencilOp"] = SerializedPropertyType.Float,
			["_StencilReadMask"] = SerializedPropertyType.Float,
			["_StencilWriteMask"] = SerializedPropertyType.Float,
			["_MainTex"] = SerializedPropertyType.Texture,
		};
		ShaderCompatibilityInput input = new("UI/White", ShaderSemanticKind.UGUI, profile, properties,
			new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase), MaterialShaderUsage.UGUI);
		const string state = "\t\t\tColorMask 0\n\t\t\tStencil {\n\t\t\t\tReadMask 0\n\t\t\t\tWriteMask 0\n\t\t\t\tComp [Disabled]\n\t\t\t\tPass Keep\n\t\t\t\tFail Keep\n\t\t\t\tZFail Keep\n\t\t\t}\n";

		string output = SemanticPassStateRewriter.Rewrite(state, input);

		await Assert.That(output.Contains("ColorMask [_ColorMask]", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("Ref [_Stencil]", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("Comp [_StencilComp]", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("Pass [_StencilOp]", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("ReadMask [_StencilReadMask]", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("WriteMask [_StencilWriteMask]", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("Fail Keep", StringComparison.Ordinal)).IsFalse();
	}

	[Test]
	public async Task SemanticPassStateRewriterKeepsNonUiPassState()
	{
		UnityVersionProfile profile = UnityVersionProfile.Create(new UnityVersion(2022, 3), RenderPipelineKind.URP);
		ShaderCompatibilityInput input = new("Hidden/Shadow", ShaderSemanticKind.Unknown, profile,
			new Dictionary<string, SerializedPropertyType>(StringComparer.OrdinalIgnoreCase),
			new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase), MaterialShaderUsage.None);
		const string state = "\t\t\tColorMask 0\n";

		string output = SemanticPassStateRewriter.Rewrite(state, input);

		await Assert.That(output).IsEqualTo(state);
	}

	[Test]
	public async Task UnvalidatedProfileDoesNotClaimBaselineShaderCapabilities()
	{
		UnityVersionProfile profile = UnityVersionProfile.Create(new UnityVersion(2021, 3));
		ShaderCompatibilityClassifier classifier = new(profile, new MaterialShaderUsageAnalyzer());
		Dictionary<string, SerializedPropertyType> properties = new(StringComparer.OrdinalIgnoreCase)
		{
			["_MainTex"] = SerializedPropertyType.Texture,
			["_Alpha"] = SerializedPropertyType.Float,
		};

		ShaderSemanticKind kind = classifier.Classify("Shader Graphs/Fog", properties,
			new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase), MaterialShaderUsage.PropertyBlockDriven);

		await Assert.That(profile.ShaderCapabilities).IsEmpty();
		await Assert.That(profile.KnownPatches).IsEmpty();
		await Assert.That(kind).IsEqualTo(ShaderSemanticKind.Textured);
	}

	[Test]
	public async Task RuntimeAssetDiagnosticsReportPathsAndMappings()
	{
		const string fmod = "sourceBankPath: Example/Build\n  BuildDirectory: Desktop\n";
		const string font = "m_CharacterTable:\n  - m_ElementType: 1\n    m_Unicode: 95\n  m_AtlasTextures:\n";
		const string missingFont = "m_CharacterTable:\n  - m_ElementType: 1\n  m_AtlasTextures:\n";
		const string script = "[DllImport(\"example_native\")] static extern void Init();\n[Unity.Collections.LowLevel.Unsafe.LibraryImport(\"other_native\")] static partial void Work();\n";

		await Assert.That(RuntimeAssetDiagnostics.FindFmodBankPaths(fmod)).Contains("Example/Build");
		await Assert.That(RuntimeAssetDiagnostics.FindFmodBankPaths(fmod)).Contains("Desktop");
		await Assert.That(RuntimeAssetDiagnostics.HasUnderlineGlyphMapping(font)).IsTrue();
		await Assert.That(RuntimeAssetDiagnostics.HasUnderlineGlyphMapping(missingFont)).IsFalse();
		await Assert.That(RuntimeAssetDiagnostics.FindNativeImports(script)).Contains("example_native");
		await Assert.That(RuntimeAssetDiagnostics.FindNativeImports(script)).Contains("other_native");
	}

	[Test]
	public async Task RuntimeScannerHonorsKnownPatchProfile()
	{
		const string text = "public override void SerializeSyncVars() { }\n";

		IReadOnlyList<RuntimeCompatibilityFinding> gated = RuntimeCompatibilityScanner.ScanScript("X.cs", text, Array.Empty<string>());
		IReadOnlyList<RuntimeCompatibilityFinding> allowed = RuntimeCompatibilityScanner.ScanScript("X.cs", text, new[] { "MirrorWeaverCS0507" });

		await Assert.That(gated).IsEmpty();
		await Assert.That(allowed.Count).IsEqualTo(1);
	}

	[Test]
	public async Task UnvalidatedVersionProfileDoesNotClaimBaselinePackages()
	{
		UnityVersionProfile profile = UnityVersionProfile.Create(new UnityVersion(2021, 3));

		await Assert.That(profile.HasPackage("com.unity.render-pipelines.universal")).IsFalse();
		await Assert.That(profile.RenderPipeline).IsEqualTo(RenderPipelineKind.Unknown);
		await Assert.That(profile.ShaderCapabilities).IsEmpty();
		await Assert.That(profile.KnownPatches).IsEmpty();
	}

	[Test]
	public async Task ShaderMaterialRedirectSkipsWaterMaterialsOnly()
	{
		UnityVersionProfile profile = UnityVersionProfile.Create(new UnityVersion(2022, 3), RenderPipelineKind.URP);
		Dictionary<string, string> namesByGuid = new(StringComparer.OrdinalIgnoreCase)
		{
			["11111111111111111111111111111111"] = "Shader Graphs/Sprite-Stencil",
		};
		const string water = "Material:\n  m_Shader: {fileID: 4800000, guid: 11111111111111111111111111111111, type: 3}\n  m_SavedProperties:\n    m_TexEnvs:\n      _UVTex:\n        m_Texture: {fileID: 2800000, guid: 22222222222222222222222222222222, type: 3}\n    m_Floats:\n      _FlowY: 2.5\n      _OverlapRatio: 0.4\n";
		const string stencilOnly = "Material:\n  m_Shader: {fileID: 4800000, guid: 11111111111111111111111111111111, type: 3}\n  m_SavedProperties:\n    m_Floats:\n      _Stencil: 2\n      _StencilComp: 6\n";

		bool waterChanged = ShaderMaterialRedirect.TryRewriteMaterial(water, namesByGuid, profile, out string waterRewritten, out _);
		bool stencilChanged = ShaderMaterialRedirect.TryRewriteMaterial(stencilOnly, namesByGuid, profile, out string stencilRewritten, out _);

		await Assert.That(waterChanged).IsFalse();
		await Assert.That(waterRewritten).IsEqualTo(water);
		await Assert.That(stencilChanged).IsTrue();
		await Assert.That(stencilRewritten).Contains("guid: 13c02b14c4d048fa9653293d54f6e0e1", StringComparison.Ordinal);
	}

	[Test]
	public async Task FontAtlasMetaIsNormalizedToLinearUncompressedDataTexture()
	{
		const string input = "TextureImporter:\n  sRGBTexture: 1\n  alphaIsTransparency: 1\n  textureType: 8\n  platformSettings:\n    textureCompression: 2\n";

		bool changed = FontAtlasImportPostExporter.TryNormalizeMeta(input, out string rewritten);

		await Assert.That(changed).IsTrue();
		await Assert.That(rewritten).Contains("sRGBTexture: 0", StringComparison.Ordinal);
		await Assert.That(rewritten).Contains("alphaIsTransparency: 0", StringComparison.Ordinal);
		await Assert.That(rewritten).Contains("textureType: 0", StringComparison.Ordinal);
		await Assert.That(rewritten).Contains("textureCompression: 0", StringComparison.Ordinal);
	}

	[Test]
	public async Task DynamicTmpAtlasReferenceIsParsedOnlyForDynamicFontAssets()
	{
		const string guid = "ef41ea5a63f9459488cb61b4cd23957e";
		string dynamicFont = $"m_AtlasPopulationMode: 1\n  m_AtlasWidth: 512\n  m_AtlasHeight: 512\n  m_AtlasTextures:\n  - {{fileID: 2800000, guid: {guid}, type: 3}}\n  m_AtlasTextureIndex: 0\n";
		string staticFont = dynamicFont.Replace("m_AtlasPopulationMode: 1", "m_AtlasPopulationMode: 0", StringComparison.Ordinal);

		await Assert.That(FontAtlasImportPostExporter.TryParseDynamicAtlasReferences(dynamicFont, out IReadOnlyList<FontAtlasImportPostExporter.DynamicAtlasReference> references)).IsTrue();
		await Assert.That(references.Count).IsEqualTo(1);
		await Assert.That(references[0].Guid).IsEqualTo(guid);
		await Assert.That(references[0].Width).IsEqualTo(512);
		await Assert.That(references[0].Height).IsEqualTo(512);
		await Assert.That(FontAtlasImportPostExporter.TryParseDynamicAtlasReferences(staticFont, out _)).IsFalse();
	}

	[Test]
	public async Task MissingDynamicTmpAtlasGetsBlankPlaceholderWithExpectedGuid()
	{
		const string guid = "ef41ea5a63f9459488cb61b4cd23957e";
		string fontYaml = $"m_AtlasPopulationMode: 1\n  m_AtlasWidth: 512\n  m_AtlasHeight: 512\n  m_AtlasTextures:\n  - {{fileID: 2800000, guid: {guid}, type: 3}}\n  m_AtlasTextureIndex: 0\n";
		VirtualFileSystem fileSystem = new();
		FullConfiguration settings = new();
		settings.ExportRootPath = "/output";
		string fontDirectory = fileSystem.Path.Join(settings.ProjectRootPath, "Assets", "Resources", "fontsandmaterials");
		fileSystem.Directory.Create(fontDirectory);
		string fontPath = fileSystem.Path.Join(fontDirectory, "Fallback.asset");
		fileSystem.File.WriteAllText(fontPath, fontYaml);
		await Assert.That(fileSystem.File.Exists(fontPath)).IsTrue();
		await Assert.That(FontAtlasImportPostExporter.TryParseDynamicAtlasReferences(fileSystem.File.ReadAllText(fontPath), out IReadOnlyList<FontAtlasImportPostExporter.DynamicAtlasReference> parsed)).IsTrue();
		await Assert.That(parsed.Count).IsEqualTo(1);

		string assetsDirectory = fileSystem.Path.Join(settings.ProjectRootPath, "Assets");
		await Assert.That(fileSystem.Directory.Exists(assetsDirectory)).IsTrue();
		await Assert.That(fileSystem.Directory.EnumerateFiles(assetsDirectory, "*.asset", SearchOption.AllDirectories).Count()).IsEqualTo(1);

		// gameData is not consumed by this post-exporter.
		new FontAtlasImportPostExporter().DoPostExport(null!, settings, fileSystem);

		string reportPath = fileSystem.Path.Join(settings.AuxiliaryFilesPath, "font-atlas-import-report.txt");
		await Assert.That(fileSystem.File.Exists(reportPath)).IsTrue();
		string pngPath = fileSystem.Path.Join(fontDirectory, $"TMP Dynamic Atlas {guid[..8]}.png");
		await Assert.That(fileSystem.File.Exists(pngPath)).IsTrue();
		byte[] png = fileSystem.File.ReadAllBytes(pngPath);
		await Assert.That(png.Length).IsGreaterThan(24);
		await Assert.That(png[0]).IsEqualTo((byte)0x89);
		await Assert.That(BinaryPrimitives.ReadUInt32BigEndian(png.AsSpan(16, 4))).IsEqualTo(512u);
		await Assert.That(BinaryPrimitives.ReadUInt32BigEndian(png.AsSpan(20, 4))).IsEqualTo(512u);

		string meta = fileSystem.File.ReadAllText(pngPath + ".meta");
		await Assert.That(meta).Contains($"guid: {guid}", StringComparison.Ordinal);
		await Assert.That(meta).Contains("textureFormat: 1", StringComparison.Ordinal);
		await Assert.That(meta).Contains("isReadable: 1", StringComparison.Ordinal);
		await Assert.That(meta).Contains("maxTextureSize: 512", StringComparison.Ordinal);
		await Assert.That(meta.EndsWith('\n')).IsTrue();
		string report = fileSystem.File.ReadAllText(fileSystem.Path.Join(settings.AuxiliaryFilesPath, "font-atlas-import-report.txt"));
		await Assert.That(report).Contains("Dynamic TMP atlas placeholders created: 1", StringComparison.Ordinal);
	}

	[Test]
	public async Task ExistingAtlasMetaIsNotReplacedByPlaceholder()
	{
		const string guid = "22222222222222222222222222222222";
		string fontYaml = $"m_AtlasPopulationMode: 1\n  m_AtlasWidth: 256\n  m_AtlasHeight: 256\n  m_AtlasTextures:\n  - {{fileID: 2800000, guid: {guid}, type: 3}}\n  m_AtlasTextureIndex: 0\n";
		VirtualFileSystem fileSystem = new();
		FullConfiguration settings = new();
		settings.ExportRootPath = "/output";
		string fontDirectory = fileSystem.Path.Join(settings.ProjectRootPath, "Assets", "Fonts");
		fileSystem.Directory.Create(fontDirectory);
		fileSystem.File.WriteAllText(fileSystem.Path.Join(fontDirectory, "Dynamic.asset"), fontYaml);
		string textureDirectory = fileSystem.Path.Join(settings.ProjectRootPath, "Assets", "Textures");
		fileSystem.Directory.Create(textureDirectory);
		fileSystem.File.WriteAllText(fileSystem.Path.Join(textureDirectory, "Atlas.png.meta"), $"fileFormatVersion: 2\nguid: {guid}\nTextureImporter:\n  sRGBTexture: 0\n");

		new FontAtlasImportPostExporter().DoPostExport(null!, settings, fileSystem);

		string[] created = fileSystem.Directory.EnumerateFiles(settings.ProjectRootPath, "*.png", SearchOption.AllDirectories)
			.Where(path => fileSystem.Path.GetFileName(path).StartsWith("TMP Dynamic Atlas", StringComparison.Ordinal)).ToArray();
		await Assert.That(created.Length).IsEqualTo(0);
	}

	[Test]
	public async Task NestedManagedReferenceTypeIsResolvedBySlashOrPlusName()
	{
		using MonoManager manager = new(_ => { });
		AssemblyDefinition assembly = new("TestAssembly", new Version(1, 0, 0, 0));
		ModuleDefinition module = new("TestAssembly.dll");
		assembly.Modules.Add(module);
		TypeDefinition outer = new("TestNs", "Outer", TypeAttributes.Public);
		module.TopLevelTypes.Add(outer);
		outer.NestedTypes.Add(new TypeDefinition("", "Inner", TypeAttributes.NestedPublic));
		MemoryStream stream = new();
		module.Write(stream);
		stream.Position = 0;
		manager.Read(stream, "TestAssembly.dll");

		ScriptIdentifier slash = new("TestAssembly", "TestNs", "Outer/Inner");
		ScriptIdentifier plus = new("TestAssembly", "TestNs", "Outer+Inner");
		ScriptIdentifier fullName = new("TestAssembly", "", "TestNs.Outer/Inner");

		await Assert.That(manager.TryGetSerializableType(slash, UnityVersion.V_2022, out SerializableType? slashType, out string? slashFailure)).IsTrue();
		await Assert.That(manager.TryGetSerializableType(plus, UnityVersion.V_2022, out SerializableType? plusType, out string? plusFailure)).IsTrue();
		await Assert.That(manager.TryGetSerializableType(fullName, UnityVersion.V_2022, out SerializableType? fullNameType, out string? fullNameFailure)).IsTrue();
		await Assert.That(slashType!.FullName).IsEqualTo(plusType!.FullName);
		await Assert.That(slashType.FullName).IsEqualTo(fullNameType!.FullName);
		await Assert.That(slashFailure).IsNull();
		await Assert.That(plusFailure).IsNull();
		await Assert.That(fullNameFailure).IsNull();
	}

	[Test]
	public async Task ProfileRedirectsShaderGraphSpritesToUrpPackageShaders()
	{
		UnityVersionProfile urp = UnityVersionProfile.Create(new UnityVersion(2022, 3), RenderPipelineKind.URP);
		UnityVersionProfile builtIn = UnityVersionProfile.Create(new UnityVersion(2022, 3), RenderPipelineKind.BuiltIn);

		await Assert.That(urp.TryGetShaderRedirect("Shader Graphs/Sprite-Additive", out PackageShaderReference reference)).IsTrue();
		await Assert.That(reference.Guid).IsEqualTo("13c02b14c4d048fa9653293d54f6e0e1");
		await Assert.That(builtIn.TryGetShaderRedirect("Shader Graphs/Sprite-Additive", out _)).IsFalse();
	}

	[Test]
	public async Task ShaderMaterialRedirectRewritesOnlyMatchingShaderReference()
	{
		UnityVersionProfile profile = UnityVersionProfile.Create(new UnityVersion(2022, 3), RenderPipelineKind.URP);
		Dictionary<string, string> namesByGuid = new(StringComparer.OrdinalIgnoreCase)
		{
			["11111111111111111111111111111111"] = "Shader Graphs/Sprite-Additive",
		};
		const string material = "MonoBehaviour:\n  m_Shader: {fileID: 4800000, guid: 11111111111111111111111111111111, type: 3}\n  _Color: {r: 1, g: 1, b: 1, a: 1}\n";

		bool changed = ShaderMaterialRedirect.TryRewriteMaterial(material, namesByGuid, profile, out string rewritten, out string? sourceShaderName);

		await Assert.That(changed).IsTrue();
		await Assert.That(sourceShaderName).IsEqualTo("Shader Graphs/Sprite-Additive");
		await Assert.That(rewritten).Contains("guid: 13c02b14c4d048fa9653293d54f6e0e1", StringComparison.Ordinal);
		await Assert.That(rewritten).Contains("_Color: {r: 1, g: 1, b: 1, a: 1}", StringComparison.Ordinal);
	}

	[Test]
	public async Task VersionProfileDoesNotAssumeUrpFromVersionAlone()
	{
		UnityVersionProfile urp = UnityVersionProfile.Create(new UnityVersion(2022, 3), RenderPipelineKind.URP);
		UnityVersionProfile builtIn = UnityVersionProfile.Create(new UnityVersion(2022, 3), RenderPipelineKind.BuiltIn);

		await Assert.That(urp.HasPackage("com.unity.render-pipelines.universal")).IsTrue();
		await Assert.That(builtIn.HasPackage("com.unity.render-pipelines.universal")).IsFalse();
	}

	[Test]
	public async Task Unity63UrpProfileEnablesOfficialPackageMigration()
	{
		UnityVersionProfile urp = UnityVersionProfile.Create(new UnityVersion(6000, 3), RenderPipelineKind.URP);

		await Assert.That(urp.HasPackage("com.unity.render-pipelines.universal")).IsTrue();
		await Assert.That(urp.PackageSet["com.unity.render-pipelines.universal"]).IsEqualTo("17.3.0");
		await Assert.That(OfficialPackageMigration.IsMigratable("Unity.RenderPipelines.Universal.Runtime")).IsTrue();
		await Assert.That(OfficialPackageMigration.TryGetScriptGuid(
			"Unity.RenderPipelines.Universal.Runtime",
			"UnityEngine.Rendering.Universal",
			"UniversalRenderPipelineAsset",
			out UnityGuid guid)).IsTrue();
		await Assert.That(guid.ToString()).IsEqualTo("bf2edee5c58d82540a51f03df9d42094");
	}

	[Test]
	public async Task Unity63UrpProfileUsesFixtureVerifiedShaderCapabilitiesOnly()
	{
		UnityVersionProfile urp = UnityVersionProfile.Create(new UnityVersion(6000, 3), RenderPipelineKind.URP);

		// Verified by the Sephiria (6000.3.21f1) export fixture.
		await Assert.That(urp.ShaderCapabilities).Contains("TMPBitmapRGBA");
		await Assert.That(urp.ShaderCapabilities).Contains("UGUIStencil");
		await Assert.That(urp.ShaderCapabilities).Contains("RenderTextureDistortion");
		await Assert.That(urp.ShaderCapabilities).Contains("MaterialPropertyBlockFog");
		// All three redirects verified by the Sephiria (6000.3.21f1) fixture:
		// Sprite-Unlit/Lit fixed black trees and player; Particles/Unlit fixed wrong
		// particle color (the exported shader used obsolete _Color instead of _BaseColor).
		// GUIDs are identical to the 2022.3 baseline (URP 14.0.12 -> 17.3.0).
		await Assert.That(urp.TryGetShaderRedirect("Universal Render Pipeline/2D/Sprite-Unlit-Default", out _)).IsTrue();
		await Assert.That(urp.TryGetShaderRedirect("Universal Render Pipeline/2D/Sprite-Lit-Default", out _)).IsTrue();
		await Assert.That(urp.TryGetShaderRedirect("Universal Render Pipeline/Particles/Unlit", out _)).IsTrue();
		// Not exercised by that fixture: keep unvalidated values disabled (R-00 §5).
		await Assert.That(urp.KnownPatches).IsEmpty();
	}

	[Test]
	public async Task Unity63TmpBitmapShaderIsNotDowngradedToTextured()
	{
		UnityVersionProfile profile = UnityVersionProfile.Create(new UnityVersion(6000, 3), RenderPipelineKind.URP);
		ShaderCompatibilityClassifier classifier = new(profile, new MaterialShaderUsageAnalyzer());
		Dictionary<string, SerializedPropertyType> properties = new(StringComparer.OrdinalIgnoreCase)
		{
			["_MainTex"] = SerializedPropertyType.Texture,
			["_Color"] = SerializedPropertyType.Color,
		};

		ShaderSemanticKind kind = classifier.Classify(
			"TextMeshPro/Sol/Bitmap", properties,
			new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase), MaterialShaderUsage.TextMeshPro);

		await Assert.That(kind).IsEqualTo(ShaderSemanticKind.TMPBitmap);
	}

	[Test]
	public async Task Unity63ProfileIsDisabledForBuiltInAndUnverifiedVersions()
	{
		UnityVersionProfile builtIn = UnityVersionProfile.Create(new UnityVersion(6000, 3), RenderPipelineKind.BuiltIn);
		UnityVersionProfile unknownPipeline = UnityVersionProfile.Create(new UnityVersion(6000, 3), RenderPipelineKind.Unknown);
		UnityVersionProfile unity60Urp = UnityVersionProfile.Create(new UnityVersion(6000, 0), RenderPipelineKind.URP);
		UnityVersionProfile unity61Urp = UnityVersionProfile.Create(new UnityVersion(6000, 1), RenderPipelineKind.URP);
		UnityVersionProfile unity62Urp = UnityVersionProfile.Create(new UnityVersion(6000, 2), RenderPipelineKind.URP);
		UnityVersionProfile unity64Urp = UnityVersionProfile.Create(new UnityVersion(6000, 4), RenderPipelineKind.URP);

		await Assert.That(builtIn.HasPackage("com.unity.render-pipelines.universal")).IsFalse();
		await Assert.That(unknownPipeline.HasPackage("com.unity.render-pipelines.universal")).IsFalse();
		await Assert.That(unity60Urp.HasPackage("com.unity.render-pipelines.universal")).IsFalse();
		await Assert.That(unity61Urp.HasPackage("com.unity.render-pipelines.universal")).IsFalse();
		await Assert.That(unity62Urp.HasPackage("com.unity.render-pipelines.universal")).IsFalse();
		await Assert.That(unity64Urp.HasPackage("com.unity.render-pipelines.universal")).IsFalse();
	}

	[Test]
	public async Task Baseline2022ProfileIsUnchanged()
	{
		UnityVersionProfile baseline = UnityVersionProfile.Create(new UnityVersion(2022, 3), RenderPipelineKind.URP);

		await Assert.That(baseline.HasPackage("com.unity.render-pipelines.universal")).IsTrue();
		await Assert.That(baseline.PackageSet["com.unity.render-pipelines.universal"]).IsEqualTo("14.0.12");
		await Assert.That(baseline.ShaderCapabilities).Contains("TMPBitmapRGBA");
		await Assert.That(baseline.TryGetShaderRedirect("Universal Render Pipeline/2D/Sprite-Unlit-Default", out _)).IsTrue();
	}

	[Test]
	public async Task OfficialPackageMigrationClassifiesDllsIntoThreeGroups()
	{
		await Assert.That(OfficialPackageMigration.GetDisposition("Unity.RenderPipelines.Universal.Runtime"))
			.IsEqualTo(OfficialAssemblyDisposition.MigratableOfficialPlayer);
		await Assert.That(OfficialPackageMigration.GetDisposition("Unity.2D.Tilemap.Extras"))
			.IsEqualTo(OfficialAssemblyDisposition.OfficialWhitelist);
		await Assert.That(OfficialPackageMigration.GetDisposition("Unity.Services.Core"))
			.IsEqualTo(OfficialAssemblyDisposition.OfficialWhitelist);
		await Assert.That(OfficialPackageMigration.GetDisposition("Mirror"))
			.IsEqualTo(OfficialAssemblyDisposition.ThirdParty);
	}

	[Test]
	public async Task OfficialPackageMigrationHasVerifiedScriptGuidMapping()
	{
		bool found = OfficialPackageMigration.TryGetScriptGuid(
			"Unity.RenderPipelines.Universal.Runtime",
			"UnityEngine.Rendering.Universal",
			"UniversalRenderPipelineAsset",
			out UnityGuid guid);

		await Assert.That(found).IsTrue();
		await Assert.That(guid.ToString()).IsEqualTo("bf2edee5c58d82540a51f03df9d42094");

		bool inputFound = OfficialPackageMigration.TryGetScriptGuid(
			"Unity.InputSystem",
			"UnityEngine.InputSystem",
			"InputSystem",
			out UnityGuid inputGuid);

		await Assert.That(inputFound).IsTrue();
		await Assert.That(inputGuid.ToString()).IsEqualTo("e1523c5607084617abb64b2ad9cb1f66");
	}

	[Test]
	public async Task PackageManifestPostExporterAddsProfileDependencies()
	{
		PackageManifest manifest = TestPackageManifestPostExporter.CreateManifestForTest(new UnityVersion(2022, 3), RenderPipelineKind.URP);

		await Assert.That(manifest.Dependencies["com.unity.render-pipelines.universal"]).IsEqualTo("14.0.12");
		await Assert.That(manifest.Dependencies["com.unity.textmeshpro"]).IsEqualTo("3.0.9");
		await Assert.That(manifest.Dependencies["com.unity.modules.ui"]).IsEqualTo("1.0.0");
	}

	[Test]
	public async Task PackageManifestIncludesUnity6BuiltInModulesOnlyForUnity6()
	{
		PackageManifest unity6 = TestPackageManifestPostExporter.CreateManifestForTest(new UnityVersion(6000, 3), RenderPipelineKind.URP);
		PackageManifest unity2022 = TestPackageManifestPostExporter.CreateManifestForTest(new UnityVersion(2022, 3), RenderPipelineKind.URP);

		string[] modules = ["accessibility", "adaptiveperformance", "amd", "hierarchy", "hierarchycore", "nvidia", "subsystems", "uielementsnative", "vectorgraphics"];
		foreach (string module in modules)
		{
			string name = $"com.unity.modules.{module}";
			await Assert.That(unity6.Dependencies[name]).IsEqualTo("1.0.0");
			await Assert.That(unity2022.Dependencies.ContainsKey(name)).IsFalse();
		}
	}

	[Test]
	public async Task RuntimePatchRegistryRecordsReplayAndReexportRisk()
	{
		RuntimePatch? patch = RuntimePatchRegistry.Find("MirrorWeaverCS0507");

		await Assert.That(patch).IsNotNull();
		await Assert.That(patch!.Replay).Contains("protected override", StringComparison.Ordinal);
		await Assert.That(patch.LostOnReexport).IsTrue();
	}

	[Test]
	public async Task RuntimeCompatibilityScannerFindsKnownPatternsWithLineNumbers()
	{
		const string text = "class X\n{\n\tpublic override void SerializeSyncVars(NetworkWriter writer, bool forceAll)\n\t{\n\t}\n}\n";

		IReadOnlyList<RuntimeCompatibilityFinding> findings = RuntimeCompatibilityScanner.ScanScript("X.cs", text);

		await Assert.That(findings.Count).IsEqualTo(1);
		await Assert.That(findings[0].PatchId).IsEqualTo("MirrorWeaverCS0507");
		await Assert.That(findings[0].Line).IsEqualTo(3);
	}

	[Test]
	public async Task RuntimeCompatibilityScannerFindsAnyReadonlyStructInitializer()
	{
		const string text = "readonly struct CustomKey { }\nclass Reader\n{\n\treturn new CustomKey { Id = reader.ReadString() };\n}\n";

		IReadOnlyList<RuntimeCompatibilityFinding> findings = RuntimeCompatibilityScanner.ScanScript("Generated.cs", text);

		await Assert.That(findings.Count).IsEqualTo(1);
		await Assert.That(findings[0].PatchId).IsEqualTo("ReadOnlyStructCS0191");
		await Assert.That(findings[0].Line).IsEqualTo(4);
	}

	[Test]
	public async Task ConsoleErrorClassifierSeparatesExportDefectsFromExternalNoise()
	{
		await Assert.That(ConsoleErrorClassifier.Classify("Shader error in 'Shader Graphs/Fog'")).IsEqualTo(ConsoleErrorCategory.ShaderCompile);
		await Assert.That(ConsoleErrorClassifier.Classify("Assets/Scripts/X.cs(1,1): error CS0507: bad override")).IsEqualTo(ConsoleErrorCategory.CSharpCompile);
		await Assert.That(ConsoleErrorClassifier.Classify("Material UIWhite doesn't have _Stencil property")).IsEqualTo(ConsoleErrorCategory.MaterialProperty);
		await Assert.That(ConsoleErrorClassifier.Classify("The Grid Graph is not scanned, cannot update graph")).IsEqualTo(ConsoleErrorCategory.ExternalWhitelisted);
	}

	[Test]
	public async Task ExportFixtureRegistryMarksOnlyVerifiedBaselineAsBaseline()
	{
		ExportFixture baseline = ExportFixtureRegistry.Fixtures.Single(f => f.Name == "Unity2022.3/URP14");
		ExportFixture unity6 = ExportFixtureRegistry.Fixtures.Single(f => f.Name == "Unity6/URP17");

		await Assert.That(baseline.Status).IsEqualTo("BaselinePending");
		await Assert.That(unity6.Status).IsEqualTo("Pending");
	}

	private sealed class TestPackageManifestPostExporter : PackageManifestPostExporter
	{
		public static PackageManifest CreateManifestForTest(UnityVersion version, RenderPipelineKind renderPipeline)
		{
			return new TestPackageManifestPostExporter().CreateManifest(version, renderPipeline);
		}
	}

	private static byte[] CreateDxilContainer()
	{
		byte[] container = new byte[64];
		System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(container, 0x43425844); // "DXBC"
		System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(container.AsSpan(28), 1); // 1 chunk
		System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(container.AsSpan(32), 0x4C495844); // "DXIL"
		System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(container.AsSpan(36), 0); // chunk size
		return container;
	}
}
