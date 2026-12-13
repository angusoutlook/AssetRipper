using AssetRipper.Export.Configuration;
using AssetRipper.Processing;
using System.Text;
using System.Text.RegularExpressions;

namespace AssetRipper.Export.UnityProjects.Project;

/// <summary>
/// TMP bitmap/SDF font atlases often pack coverage data into RGB channels.
/// Unity's default sprite import settings (sRGB, alpha transparency cleanup,
/// compressed texture) can bleed those channels together. This post-exporter
/// detects atlases referenced by TMP font assets and imports them as linear,
/// uncompressed data textures.
/// </summary>
public sealed class FontAtlasImportPostExporter : IPostExporter
{
	public void DoPostExport(GameData gameData, FullConfiguration settings, FileSystem fileSystem)
	{
		ArgumentNullException.ThrowIfNull(settings);
		ArgumentNullException.ThrowIfNull(fileSystem);

		string assetsDirectory = fileSystem.Path.Join(settings.ProjectRootPath, "Assets");
		if (!fileSystem.Directory.Exists(assetsDirectory))
		{
			return;
		}

		Dictionary<string, string> metaPathByGuid = CollectMetaPaths(fileSystem, assetsDirectory);
		HashSet<string> atlasMetaPaths = CollectAtlasMetaPaths(fileSystem, assetsDirectory, metaPathByGuid);
		if (atlasMetaPaths.Count == 0)
		{
			return;
		}

		int changed = 0;
		foreach (string metaPath in atlasMetaPaths)
		{
			string text = fileSystem.File.ReadAllText(metaPath);
			if (!TryNormalizeMeta(text, out string rewritten))
			{
				continue;
			}
			fileSystem.File.WriteAllText(metaPath, rewritten);
			changed++;
		}

		StringBuilder builder = new();
		builder.AppendLine($"Font atlas import settings normalized: {changed}");
		builder.AppendLine("Applied: sRGBTexture=0, alphaIsTransparency=0, textureType=0, textureCompression=0");
		builder.AppendLine();
		fileSystem.Directory.Create(settings.AuxiliaryFilesPath);
		string reportPath = fileSystem.Path.Join(settings.AuxiliaryFilesPath, "font-atlas-import-report.txt");
		fileSystem.File.WriteAllText(reportPath, builder.ToString());
	}

	public static bool TryNormalizeMeta(string text, out string rewritten)
	{
		ArgumentNullException.ThrowIfNull(text);

		string result = Regex.Replace(text, @"(?m)^([ \t]*)sRGBTexture:[ \t]*1[ \t]*\r?$", "$1sRGBTexture: 0");
		result = Regex.Replace(result, @"(?m)^([ \t]*)alphaIsTransparency:[ \t]*1[ \t]*\r?$", "$1alphaIsTransparency: 0");
		result = Regex.Replace(result, @"(?m)^([ \t]*)textureType:[ \t]*[1-9][0-9]*[ \t]*\r?$", "$1textureType: 0");
		result = Regex.Replace(result, @"(?m)^([ \t]*)textureCompression:[ \t]*[1-9][0-9]*[ \t]*\r?$", "$1textureCompression: 0");

		rewritten = result;
		return !string.Equals(result, text, StringComparison.Ordinal);
	}

	private static Dictionary<string, string> CollectMetaPaths(FileSystem fileSystem, string assetsDirectory)
	{
		Dictionary<string, string> result = new(StringComparer.OrdinalIgnoreCase);
		foreach (string path in fileSystem.Directory.EnumerateFiles(assetsDirectory, "*.meta", SearchOption.AllDirectories))
		{
			string text = fileSystem.File.ReadAllText(path);
			Match match = Regex.Match(text, @"(?m)^guid:\s*([0-9a-fA-F]+)", RegexOptions.CultureInvariant);
			if (match.Success)
			{
				result[match.Groups[1].Value] = path;
			}
		}
		return result;
	}

	private static HashSet<string> CollectAtlasMetaPaths(FileSystem fileSystem, string assetsDirectory, IReadOnlyDictionary<string, string> metaPathByGuid)
	{
		HashSet<string> result = new(StringComparer.Ordinal);
		foreach (string path in fileSystem.Directory.EnumerateFiles(assetsDirectory, "*.asset", SearchOption.AllDirectories))
		{
			string text = fileSystem.File.ReadAllText(path);
			int marker = text.IndexOf("m_AtlasTextures:", StringComparison.Ordinal);
			if (marker < 0)
			{
				continue;
			}

			int end = text.IndexOf("\n  m_", marker + 1, StringComparison.Ordinal);
			if (end < 0)
			{
				end = Math.Min(text.Length, marker + 4096);
			}
			string section = text[marker..end];
			foreach (Match match in Regex.Matches(section, @"guid:\s*([0-9a-fA-F]{32})", RegexOptions.CultureInvariant))
			{
				if (metaPathByGuid.TryGetValue(match.Groups[1].Value, out string? metaPath)
					&& metaPath.EndsWith(".meta", StringComparison.OrdinalIgnoreCase))
				{
					result.Add(metaPath);
				}
			}
		}
		return result;
	}
}
