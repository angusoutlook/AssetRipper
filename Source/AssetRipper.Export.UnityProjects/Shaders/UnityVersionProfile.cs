using AssetRipper.Primitives;

namespace AssetRipper.Export.UnityProjects.Shaders;

public enum RenderPipelineKind
{
	Unknown,
	BuiltIn,
	URP,
	HDRP,
}

/// <summary>
/// Version-scoped data for shader export decisions. Values are deliberately
/// empty for unvalidated versions: callers must add a fixture before adding
/// mappings that were verified only for the 2022.3 baseline.
/// </summary>
public sealed class UnityVersionProfile
{
	private static readonly string[] BaselineShaderCapabilities =
	[
		"TMPBitmapRGBA",
		"UGUIStencil",
		"MaterialPropertyBlockFog",
		"RenderTextureDistortion",
	];

	private static readonly string[] BaselineKnownPatches =
	[
		"MirrorWeaverCS0507",
		"ReadOnlyStructCS0191",
		"UniTaskParticleCallback",
		"SteamRestartAppIfNecessary",
		"FmodPlatformSettings",
	];

	private static readonly Dictionary<string, PackageShaderReference> BaselinePackageShaderRedirects = new(StringComparer.OrdinalIgnoreCase)
	{
		["Universal Render Pipeline/2D/Sprite-Unlit-Default"] = new("13c02b14c4d048fa9653293d54f6e0e1", 4800000),
		["Universal Render Pipeline/2D/Sprite-Lit-Default"] = new("e260cfa7296ee7642b167f1eb5be5023", 4800000),
		["Universal Render Pipeline/Particles/Unlit"] = new("0406db5a14f94604a8c57ccfbc9f3b46", 4800000),
	};

	private static readonly Dictionary<string, string> BaselineUrpPackageSet = new(StringComparer.OrdinalIgnoreCase)
	{
		["com.unity.render-pipelines.universal"] = "14.0.12",
		["com.unity.inputsystem"] = "1.7.0",
		["com.unity.textmeshpro"] = "3.0.9",
		["com.unity.ugui"] = "1.0.0",
		["com.unity.timeline"] = "1.7.7",
		["com.unity.visualeffectgraph"] = "14.0.12",
		["com.unity.2d.animation"] = "9.2.0",
		["com.unity.2d.common"] = "8.1.0",
		["com.unity.2d.spriteshape"] = "9.1.0",
		["com.unity.ai.navigation"] = "1.1.6",
		["com.unity.collections"] = "2.6.8",
		["com.unity.memoryprofiler"] = "1.1.6",
		["com.unity.profiling.core"] = "1.0.2",
		["com.unity.visualscripting"] = "1.9.4",
	};

	/// <summary>
	/// Shader capabilities verified for Unity 6.3 URP against the Sephiria fixture
	/// (6000.3.21f1, URP 17.3, Mono). Each capability was confirmed by comparing
	/// exported shader behavior with the working 2022.3 export: TMPBitmapRGBA
	/// (channel-packed font atlas), UGUIStencil (ColorMask/stencil on UI + TMP passes),
	/// RenderTextureDistortion (fullscreen glitch/distortion pass sampling), and
	/// MaterialPropertyBlockFog (fullscreen fog overlay consuming _Alpha/_FogSize/
	/// _CameraPos/_FogSpeed instead of a white fallback texture).
	/// Capabilities not exercised by that fixture are deliberately omitted.
	/// </summary>
	private static readonly string[] Unity63ShaderCapabilities =
	[
		"TMPBitmapRGBA",
		"UGUIStencil",
		"RenderTextureDistortion",
		"MaterialPropertyBlockFog",
	];

	/// <summary>
	/// Unity 6.3 URP package set verified against the 6000.3.25f1 URP sample project.
	/// Shader redirects are shared with the 2022.3 baseline because the three shader
	/// GUIDs are identical in URP 14.0.12 and 17.3.0, verified by the Sephiria fixture.
	/// Known patches remain empty: the 2022.3 values have not been validated for Unity 6.3.
	/// </summary>
	private static readonly Dictionary<string, string> Unity63UrpPackageSet = new(StringComparer.OrdinalIgnoreCase)
	{
		["com.unity.render-pipelines.universal"] = "17.3.0",
		["com.unity.render-pipelines.universal-config"] = "17.0.3",
		["com.unity.inputsystem"] = "1.20.0",
		["com.unity.ugui"] = "2.0.0",
		["com.unity.timeline"] = "1.8.13",
		["com.unity.visualeffectgraph"] = "17.3.0",
		["com.unity.collections"] = "2.6.8",
		["com.unity.memoryprofiler"] = "1.1.12",
		["com.unity.profiling.core"] = "1.0.3",
	};

	public UnityVersionProfile(
		UnityVersion version,
		RenderPipelineKind renderPipeline,
		IReadOnlyDictionary<string, string> packageSet,
		IReadOnlyCollection<string> shaderCapabilities,
		IReadOnlyCollection<string> knownPatches,
		IReadOnlyDictionary<string, PackageShaderReference>? packageShaderRedirects = null)
	{
		Version = version;
		RenderPipeline = renderPipeline;
		PackageSet = packageSet ?? throw new ArgumentNullException(nameof(packageSet));
		ShaderCapabilities = shaderCapabilities ?? throw new ArgumentNullException(nameof(shaderCapabilities));
		KnownPatches = knownPatches ?? throw new ArgumentNullException(nameof(knownPatches));
		PackageShaderRedirects = packageShaderRedirects ?? new Dictionary<string, PackageShaderReference>(StringComparer.OrdinalIgnoreCase);
	}

	public UnityVersion Version { get; }
	public RenderPipelineKind RenderPipeline { get; }
	public IReadOnlyDictionary<string, string> PackageSet { get; }
	public IReadOnlyCollection<string> ShaderCapabilities { get; }
	public string ScriptCompatibility => Version.Major >= 2020 ? "Roslyn C# 8 era" : "Legacy C# compiler era";
	public IReadOnlyCollection<string> KnownPatches { get; }
	public IReadOnlyDictionary<string, PackageShaderReference> PackageShaderRedirects { get; }

	public bool HasPackage(string packageName) => PackageSet.ContainsKey(packageName);

	public bool TryGetShaderRedirect(string shaderName, out PackageShaderReference reference)
	{
		ArgumentNullException.ThrowIfNull(shaderName);

		if (PackageShaderRedirects.TryGetValue(shaderName, out reference!))
		{
			return true;
		}
		if (shaderName.StartsWith("Shader Graphs/Sprite", StringComparison.OrdinalIgnoreCase)
			|| shaderName.Contains("/URP/Sprite", StringComparison.OrdinalIgnoreCase))
		{
			return PackageShaderRedirects.TryGetValue("Universal Render Pipeline/2D/Sprite-Unlit-Default", out reference!);
		}
		reference = null!;
		return false;
	}

	public static UnityVersionProfile Create(UnityVersion version)
	{
		return Create(version, RenderPipelineKind.Unknown);
	}

	public static UnityVersionProfile Create(UnityVersion version, RenderPipelineKind renderPipeline)
	{
		if (version.Major == 2022 && version.Minor == 3 && renderPipeline is RenderPipelineKind.URP)
		{
			return new UnityVersionProfile(
				version,
				renderPipeline,
				BaselineUrpPackageSet,
				BaselineShaderCapabilities,
				BaselineKnownPatches,
				BaselinePackageShaderRedirects);
		}

		if (version.Major == 6000 && version.Minor == 3 && renderPipeline is RenderPipelineKind.URP)
		{
			return new UnityVersionProfile(
				version,
				renderPipeline,
				Unity63UrpPackageSet,
				Unity63ShaderCapabilities,
				Array.Empty<string>(),
				BaselinePackageShaderRedirects);
		}

		return new UnityVersionProfile(
			version,
			renderPipeline,
			new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase),
			Array.Empty<string>(),
			Array.Empty<string>());
	}
}
