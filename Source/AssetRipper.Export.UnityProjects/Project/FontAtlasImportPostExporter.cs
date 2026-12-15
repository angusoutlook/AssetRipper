using AssetRipper.Export.Configuration;
using AssetRipper.Export.Modules.Textures;
using AssetRipper.Import.Logging;
using AssetRipper.Processing;
using AssetRipper.TextureDecoder.Rgb.Formats;
using System.Globalization;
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
		IReadOnlyList<DynamicAtlasReference> missingAtlases = CollectMissingDynamicAtlases(fileSystem, assetsDirectory, metaPathByGuid);
		if (atlasMetaPaths.Count == 0 && missingAtlases.Count == 0)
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

		List<string> created = [];
		foreach (DynamicAtlasReference atlas in missingAtlases)
		{
			string pngPath = GetPlaceholderPath(fileSystem, assetsDirectory, atlas);
			CreatePlaceholder(fileSystem, pngPath, atlas);
			created.Add($"{atlas.Guid} -> {pngPath} ({atlas.Width}x{atlas.Height})");
		}
		if (created.Count > 0)
		{
			Logger.Info(LogCategory.Export, $"Created {created.Count} placeholder atlas texture(s) for dynamic TMP font assets.");
		}

		StringBuilder builder = new();
		builder.AppendLine($"Font atlas import settings normalized: {changed}");
		builder.AppendLine("Applied: sRGBTexture=0, alphaIsTransparency=0, textureType=0, textureCompression=0");
		builder.AppendLine($"Dynamic TMP atlas placeholders created: {created.Count}");
		foreach (string line in created)
		{
			builder.AppendLine(line);
		}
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

	public readonly record struct DynamicAtlasReference(string Guid, int Width, int Height, string Directory = "");

	private const int MaxPlaceholderDimension = 4096;

	/// <summary>
	/// Dynamic TMP font assets have an empty atlas by design: glyphs are packed at runtime.
	/// AssetRipper cannot convert that texture to a bitmap, so the exported font asset ends up
	/// with a dangling atlas reference. Detect that exact asset structure and create a blank
	/// placeholder with the expected dimensions and GUID.
	/// </summary>
	public static bool TryParseDynamicAtlasReferences(string fontAssetText, out IReadOnlyList<DynamicAtlasReference> references)
	{
		List<DynamicAtlasReference> result = [];
		references = result;

		if (!Regex.IsMatch(fontAssetText, @"(?m)^[ \t]*m_AtlasPopulationMode:[ \t]*1[ \t]*\r?$", RegexOptions.CultureInvariant)
			|| !TryParseDimension(fontAssetText, "m_AtlasWidth", out int width)
			|| !TryParseDimension(fontAssetText, "m_AtlasHeight", out int height)
			|| width <= 0 || height <= 0
			|| width > MaxPlaceholderDimension || height > MaxPlaceholderDimension)
		{
			return false;
		}

		int marker = fontAssetText.IndexOf("m_AtlasTextures:", StringComparison.Ordinal);
		if (marker < 0)
		{
			return false;
		}
		int end = fontAssetText.IndexOf("\n  m_", marker + 1, StringComparison.Ordinal);
		if (end < 0)
		{
			end = Math.Min(fontAssetText.Length, marker + 4096);
		}
		string section = fontAssetText[marker..end];
		foreach (Match match in Regex.Matches(section, @"guid:\s*([0-9a-fA-F]{32})", RegexOptions.CultureInvariant))
		{
			result.Add(new(match.Groups[1].Value.ToLowerInvariant(), width, height));
		}
		return result.Count > 0;
	}

	public static string BuildPlaceholderMeta(DynamicAtlasReference atlas)
	{
		int maxTextureSize = 32;
		while (maxTextureSize < Math.Max(atlas.Width, atlas.Height) && maxTextureSize < MaxPlaceholderDimension)
		{
			maxTextureSize *= 2;
		}

		return $$"""
			fileFormatVersion: 2
			guid: {{atlas.Guid}}
			TextureImporter:
			  serializedVersion: 13
			  internalIDToNameTable: []
			  externalObjects: {}
			  mipmaps:
			    mipMapMode: 0
			    enableMipMap: 0
			    sRGBTexture: 0
			    linearTexture: 0
			    fadeOut: 0
			    borderMipMap: 0
			    mipMapsPreserveCoverage: 0
			    alphaTestReferenceValue: 0.5
			    mipMapFadeDistanceStart: 1
			    mipMapFadeDistanceEnd: 3
			  bumpmap:
			    convertToNormalMap: 0
			    heightScale: 0.25
			    normalMapFilter: 0
			    flipGreenChannel: 0
			  isReadable: 1
			  streamingMipmaps: 0
			  streamingMipmapsPriority: 0
			  vTOnly: 0
			  ignoreMipmapLimit: 0
			  grayScaleToAlpha: 0
			  generateCubemap: 6
			  cubemapConvolution: 0
			  seamlessCubemap: 0
			  textureFormat: 1
			  maxTextureSize: {{maxTextureSize}}
			  textureSettings:
			    serializedVersion: 2
			    filterMode: 1
			    aniso: 1
			    mipBias: 0
			    wrapU: 0
			    wrapV: 0
			    wrapW: 0
			  nPOTScale: 0
			  lightmap: 0
			  compressionQuality: 50
			  spriteMode: 0
			  spriteExtrude: 1
			  spriteMeshType: 0
			  alignment: 0
			  spritePivot: {x: 0.5, y: 0.5}
			  spritePixelsToUnits: 100
			  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
			  spriteGenerateFallbackPhysicsShape: 1
			  alphaUsage: 1
			  alphaIsTransparency: 0
			  spriteTessellationDetail: -1
			  textureType: 0
			  textureShape: 1
			  singleChannelComponent: 0
			  flipbookRows: 1
			  flipbookColumns: 1
			  maxTextureSizeSet: 0
			  compressionQualitySet: 0
			  textureFormatSet: 0
			  ignorePngGamma: 0
			  applyGammaDecoding: 0
			  swizzle: 50462976
			  cookieLightType: 0
			  platformSettings:
			  - serializedVersion: 4
			    buildTarget: DefaultTexturePlatform
			    maxTextureSize: {{maxTextureSize}}
			    resizeAlgorithm: 0
			    textureFormat: -1
			    textureCompression: 0
			    compressionQuality: 50
			    crunchedCompression: 0
			    allowsAlphaSplitting: 0
			    overridden: 0
			    ignorePlatformSupport: 0
			    androidETC2FallbackOverride: 0
			    forceMaximumCompressionQuality_BC6H_BC7: 0
			  spriteSheet:
			    serializedVersion: 2
			    sprites: []
			    outline: []
			    customData:
			      physicsShape: []
			    bones: []
			    indices: []
			    edges: []
			    weights: []
			    secondaryTextures: []
			    spriteCustomMetadata:
			      entries: []
			    nameFileIdTable: {}
			  mipmapLimitGroupName:
			  pSDRemoveMatte: 0
			  userData:
			  assetBundleName:
			  assetBundleVariant:
			""" + "\n";
	}

	private static bool TryParseDimension(string text, string name, out int value)
	{
		value = 0;
		Match match = Regex.Match(text, $@"(?m)^[ \t]*{Regex.Escape(name)}:[ \t]*(\d+)[ \t]*\r?$", RegexOptions.CultureInvariant);
		return match.Success && int.TryParse(match.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out value);
	}

	private static IReadOnlyList<DynamicAtlasReference> CollectMissingDynamicAtlases(FileSystem fileSystem, string assetsDirectory, IReadOnlyDictionary<string, string> metaPathByGuid)
	{
		Dictionary<string, DynamicAtlasReference> result = new(StringComparer.Ordinal);
		foreach (string path in fileSystem.Directory.EnumerateFiles(assetsDirectory, "*.asset", SearchOption.AllDirectories))
		{
			string text = fileSystem.File.ReadAllText(path);
			if (!TryParseDynamicAtlasReferences(text, out IReadOnlyList<DynamicAtlasReference> references))
			{
				continue;
			}
			foreach (DynamicAtlasReference reference in references)
			{
				if (!metaPathByGuid.ContainsKey(reference.Guid))
				{
					result.TryAdd(reference.Guid, reference with { Directory = fileSystem.Path.GetDirectoryName(path)! });
				}
			}
		}
		return result.Values.ToArray();
	}

	private static string GetPlaceholderPath(FileSystem fileSystem, string assetsDirectory, DynamicAtlasReference atlas)
	{
		string directory = string.IsNullOrEmpty(atlas.Directory) ? assetsDirectory : atlas.Directory;
		string baseName = $"TMP Dynamic Atlas {atlas.Guid[..8]}";
		string path = fileSystem.Path.Join(directory, baseName + ".png");
		int suffix = 1;
		while (fileSystem.File.Exists(path) || fileSystem.File.Exists(path + ".meta"))
		{
			path = fileSystem.Path.Join(directory, $"{baseName} ({suffix++}).png");
		}
		return path;
	}

	private static void CreatePlaceholder(FileSystem fileSystem, string path, DynamicAtlasReference atlas)
	{
		DirectBitmap bitmap = new DirectBitmap<ColorRGBA<byte>, byte>(atlas.Width, atlas.Height);
		using (Stream stream = fileSystem.File.Create(path))
		{
			bitmap.Save(stream, ImageExportFormat.Png);
		}
		fileSystem.File.WriteAllText(path + ".meta", BuildPlaceholderMeta(atlas));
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
