using AssetRipper.Export.UnityProjects.Shaders;
using System.Text.RegularExpressions;

namespace AssetRipper.Export.UnityProjects.Project;

/// <summary>
/// Rewrites exported material shader references to the official package
/// shaders described by the active version profile. This avoids relying on
/// semantic templates for shaders that already exist in a Unity package.
/// </summary>
public static class ShaderMaterialRedirect
{
	private static readonly Regex ShaderNameRegex = new(@"^\s*Shader\s+""([^""]+)""", RegexOptions.Multiline | RegexOptions.CultureInvariant);
	private static readonly Regex GuidRegex = new(@"(?m)^guid:\s*([0-9a-fA-F]+)", RegexOptions.CultureInvariant);
	private static readonly Regex ShaderReferenceRegex = new(@"(?m)^(\s*m_Shader:\s*\{fileID:\s*)(-?\d+)(,\s*guid:\s*)([0-9a-fA-F]+)(,\s*type:\s*)(\d+)(\})", RegexOptions.CultureInvariant);

	public static IReadOnlyDictionary<string, string> CollectShaderNames(FileSystem fileSystem, string assetsDirectory)
	{
		ArgumentNullException.ThrowIfNull(fileSystem);
		ArgumentNullException.ThrowIfNull(assetsDirectory);

		Dictionary<string, string> namesByGuid = new(StringComparer.OrdinalIgnoreCase);
		if (!fileSystem.Directory.Exists(assetsDirectory))
		{
			return namesByGuid;
		}

		foreach (string shaderPath in fileSystem.Directory.EnumerateFiles(assetsDirectory, "*.shader", SearchOption.AllDirectories))
		{
			string metaPath = $"{shaderPath}.meta";
			if (!fileSystem.File.Exists(metaPath))
			{
				continue;
			}

			Match guidMatch = GuidRegex.Match(fileSystem.File.ReadAllText(metaPath));
			Match nameMatch = ShaderNameRegex.Match(fileSystem.File.ReadAllText(shaderPath));
			if (!guidMatch.Success || !nameMatch.Success)
			{
				continue;
			}

			namesByGuid[guidMatch.Groups[1].Value] = nameMatch.Groups[1].Value;
		}
		return namesByGuid;
	}

	public static bool TryRewriteMaterial(string text, IReadOnlyDictionary<string, string> namesByGuid, UnityVersionProfile profile, out string rewritten, out string? sourceShaderName)
	{
		ArgumentNullException.ThrowIfNull(text);
		ArgumentNullException.ThrowIfNull(namesByGuid);
		ArgumentNullException.ThrowIfNull(profile);

		rewritten = text;
		sourceShaderName = null;
		Match match = ShaderReferenceRegex.Match(text);
		if (!match.Success)
		{
			return false;
		}

		string currentGuid = match.Groups[4].Value;
		if (!namesByGuid.TryGetValue(currentGuid, out sourceShaderName))
		{
			return false;
		}
		if (!profile.TryGetShaderRedirect(sourceShaderName, out PackageShaderReference target))
		{
			return false;
		}
		if (HasWaterRenderingState(text))
		{
			// Water reflection materials encode UV distortion in _UVTex/_FlowY
			// and rely on stencil state. A package sprite shader cannot replace them.
			return false;
		}

		string replacement = $"{match.Groups[1].Value}{target.FileId}{match.Groups[3].Value}{target.Guid}{match.Groups[5].Value}3{match.Groups[7].Value}";
		rewritten = text[..match.Index] + replacement + text[(match.Index + match.Length)..];
		return !string.Equals(rewritten, text, StringComparison.Ordinal);
	}

	private static bool HasWaterRenderingState(string materialText)
	{
		Match uvTex = Regex.Match(materialText, @"(?m)^\s*_UVTex:\s*\r?\n\s*m_Texture:\s*\{fileID:\s*-?\d+,\s*guid:\s*([0-9a-fA-F]+)", RegexOptions.CultureInvariant);
		if (!uvTex.Success || uvTex.Groups[1].Value.Equals("00000000000000000000000000000000", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return Regex.IsMatch(materialText, @"(?m)^\s*_(?:FlowY|OverlapRatio):\s*", RegexOptions.CultureInvariant);
	}
}
