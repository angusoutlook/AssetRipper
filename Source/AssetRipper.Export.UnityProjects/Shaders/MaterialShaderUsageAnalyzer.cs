using AssetRipper.Assets;
using AssetRipper.SourceGenerated.Classes.ClassID_21;
using AssetRipper.SourceGenerated.Classes.ClassID_48;

namespace AssetRipper.Export.UnityProjects.Shaders;

/// <summary>
/// Collects coarse material usage hints per shader name. These hints are
/// deliberately limited to facts visible in serialized materials; they refine
/// classification but never override explicit shader properties or tags.
/// </summary>
public sealed class MaterialShaderUsageAnalyzer
{
	private readonly Dictionary<string, MaterialShaderUsage> usageByShader = new(StringComparer.OrdinalIgnoreCase);

	public void Analyze(IEnumerable<IUnityObjectBase> assets)
	{
		ArgumentNullException.ThrowIfNull(assets);

		foreach (IMaterial material in assets.OfType<IMaterial>())
		{
			IShader? shader = material.Shader_C21P;
			if (shader is null)
			{
				continue;
			}

			string shaderName = shader.Name.String;
			string materialName = material.Name.String;
			MaterialShaderUsage usage = MaterialShaderUsage.None;

			if (Contains(shaderName, "tmp", "textmeshpro") || Contains(materialName, "tmp", "font"))
			{
				usage |= MaterialShaderUsage.TextMeshPro;
			}

			if (Contains(shaderName, "ui/", "unity ui") || Contains(materialName, "ui"))
			{
				usage |= MaterialShaderUsage.UGUI;
			}

		if (Contains(shaderName, "fog", "water", "distortion", "glitch", "warp")
			|| Contains(materialName, "fog", "water"))
			{
				usage |= MaterialShaderUsage.PropertyBlockDriven;
			}

			if (Contains(shaderName, "fullscreen", "fs-", "postprocess", "screen", "blit", "imageeffect")
			|| Contains(materialName, "fullscreen"))
			{
				usage |= MaterialShaderUsage.Fullscreen;
			}

			if (usageByShader.TryGetValue(shaderName, out MaterialShaderUsage existing))
			{
				usage |= existing;
			}

			usageByShader[shaderName] = usage;
		}
	}

	public MaterialShaderUsage GetUsage(IShader shader)
	{
		ArgumentNullException.ThrowIfNull(shader);
		return usageByShader.TryGetValue(shader.Name.String, out MaterialShaderUsage usage) ? usage : MaterialShaderUsage.None;
	}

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
