using AssetRipper.Assets.Generics;
using AssetRipper.SourceGenerated.Classes.ClassID_48;
using AssetRipper.SourceGenerated.Extensions;
using AssetRipper.SourceGenerated.Extensions.Enums.Shader.SerializedShader;
using AssetRipper.SourceGenerated.Subclasses.SerializedProperty;
using AssetRipper.SourceGenerated.Subclasses.SerializedSubShader;

namespace AssetRipper.Export.UnityProjects.Shaders;

/// <summary>
/// Chooses a semantic template from shader identity, serialized properties,
/// ShaderGraph tags, version profile, and observed material usage.
/// </summary>
public sealed class ShaderCompatibilityClassifier
{
	private readonly UnityVersionProfile profile;
	private readonly MaterialShaderUsageAnalyzer usageAnalyzer;

	public ShaderCompatibilityClassifier(UnityVersionProfile profile, MaterialShaderUsageAnalyzer usageAnalyzer)
	{
		this.profile = profile ?? throw new ArgumentNullException(nameof(profile));
		this.usageAnalyzer = usageAnalyzer ?? throw new ArgumentNullException(nameof(usageAnalyzer));
	}

	public ShaderCompatibilityInput CreateInput(IShader shader)
	{
		ArgumentNullException.ThrowIfNull(shader);

		Dictionary<string, SerializedPropertyType> properties = new(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, string> tags = new(StringComparer.OrdinalIgnoreCase);
		if (shader.ParsedForm is { } parsedForm)
		{
			foreach (ISerializedProperty property in parsedForm.PropInfo.Props)
			{
				properties[property.Name.String] = property.GetType_();
			}

			foreach (ISerializedSubShader subShader in parsedForm.SubShaders)
			{
				foreach (AssetPair<Utf8String, Utf8String> pair in subShader.Tags.Tags)
				{
					tags[pair.Key.String] = pair.Value.String;
				}
			}
		}

		string name = shader.Name.String;
		MaterialShaderUsage usage = usageAnalyzer.GetUsage(shader);
		ShaderSemanticKind kind = Classify(name, properties, tags, usage);
		return new ShaderCompatibilityInput(name, kind, profile, properties, tags, usage);
	}

	public ShaderSemanticKind Classify(
		string shaderName,
		IReadOnlyDictionary<string, SerializedPropertyType> properties,
		IReadOnlyDictionary<string, string> tags,
		MaterialShaderUsage usage)
	{
		ArgumentNullException.ThrowIfNull(shaderName);
		ArgumentNullException.ThrowIfNull(properties);
		ArgumentNullException.ThrowIfNull(tags);

		return ApplyProfileGate(ClassifyUnchecked(shaderName, properties, tags, usage), properties);
	}

	private static ShaderSemanticKind ClassifyUnchecked(
		string shaderName,
		IReadOnlyDictionary<string, SerializedPropertyType> properties,
		IReadOnlyDictionary<string, string> tags,
		MaterialShaderUsage usage)
	{
		string name = shaderName.ToLowerInvariant();
		bool isTmp = usage.HasFlag(MaterialShaderUsage.TextMeshPro) || Contains(name, "tmp", "textmeshpro");
		bool isUi = usage.HasFlag(MaterialShaderUsage.UGUI) || name.StartsWith("ui/", StringComparison.Ordinal);
		bool isFullscreen = usage.HasFlag(MaterialShaderUsage.Fullscreen)
			|| Contains(name, "fullscreen", "fs-", "postprocess");
		bool hasStencil = properties.ContainsKey("_Stencil") || properties.ContainsKey("_ClipRect");
		bool hasTexture = properties.Values.Any(IsTextureProperty);

		if (isTmp && (Contains(name, "bitmap") || properties.ContainsKey("_FaceTex")))
		{
			return ShaderSemanticKind.TMPBitmap;
		}
		if (isTmp)
		{
			return ShaderSemanticKind.TMPSdf;
		}
		if (Contains(name, "water") && (properties.ContainsKey("_Texture2D") || properties.ContainsKey("_WaterTexture")))
		{
			return ShaderSemanticKind.WaterReflection;
		}
		if (Contains(name, "fog")
			&& (properties.ContainsKey("_Alpha") || usage.HasFlag(MaterialShaderUsage.PropertyBlockDriven)))
		{
			return ShaderSemanticKind.PropertyDrivenFog;
		}
		if ((isFullscreen || Contains(name, "distortion", "glitch", "warp", "imageeffect"))
			&& hasTexture)
		{
			return ShaderSemanticKind.FullscreenDistortion;
		}
		if (isUi || hasStencil || IsSpriteUnlitTag(tags))
		{
			return ShaderSemanticKind.UGUI;
		}
		if (Contains(name, "sprite", "sprites/default"))
		{
			return ShaderSemanticKind.ShaderGraphSpriteUnlit;
		}
		if (hasTexture)
		{
			return ShaderSemanticKind.Textured;
		}
		return ShaderSemanticKind.Unknown;
	}

	private ShaderSemanticKind ApplyProfileGate(ShaderSemanticKind kind, IReadOnlyDictionary<string, SerializedPropertyType> properties)
	{
		string? capability = kind switch
		{
			ShaderSemanticKind.TMPBitmap => "TMPBitmapRGBA",
			ShaderSemanticKind.UGUI => "UGUIStencil",
			ShaderSemanticKind.PropertyDrivenFog => "MaterialPropertyBlockFog",
			ShaderSemanticKind.WaterReflection or ShaderSemanticKind.FullscreenDistortion => "RenderTextureDistortion",
			_ => null,
		};
		if (capability is null || profile.ShaderCapabilities.Any(value => string.Equals(value, capability, StringComparison.OrdinalIgnoreCase)))
		{
			return kind;
		}
		return properties.Values.Any(IsTextureProperty) ? ShaderSemanticKind.Textured : ShaderSemanticKind.Unknown;
	}

	private static bool IsSpriteUnlitTag(IReadOnlyDictionary<string, string> tags)
	{
		foreach ((string key, string value) in tags)
		{
			if (key.Equals("ShaderGraphTargetId", StringComparison.OrdinalIgnoreCase)
				&& value.Contains("SpriteUnlit", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsTextureProperty(SerializedPropertyType type) => type == SerializedPropertyType.Texture;

	private static bool Contains(string value, params string[] candidates)
	{
		foreach (string candidate in candidates)
		{
			if (value.Contains(candidate, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}
}
