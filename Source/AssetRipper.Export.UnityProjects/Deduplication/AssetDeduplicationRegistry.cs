using AssetRipper.Assets;
using AssetRipper.Export.Configuration;
using AssetRipper.Export.Modules.Audio;
using AssetRipper.Export.UnityProjects.Audio;
using AssetRipper.Import.Logging;
using AssetRipper.SourceGenerated.Classes.ClassID_49;
using AssetRipper.SourceGenerated.Classes.ClassID_83;
using AssetRipper.SourceGenerated.Classes.ClassID_152;
using AssetRipper.SourceGenerated.Classes.ClassID_329;
using AssetRipper.SourceGenerated.Extensions;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace AssetRipper.Export.UnityProjects.Deduplication;

/// <summary>
/// Content-based asset deduplication registry.
/// Supported types are intentionally limited to assets whose exported bytes and import semantics can be
/// represented safely by a content key. Scene, prefab, MonoBehaviour, AnimatorController, Font, Texture,
/// Mesh, Shader and MonoScript assets are excluded because their references or importer metadata make
/// content-only equivalence unsafe.
/// </summary>
public sealed class AssetDeduplicationRegistry
{
	private readonly FullConfiguration settings;
	private readonly Dictionary<string, IExportCollection> canonicalCollections = new();
	private int redirectedCount;

	public AssetDeduplicationRegistry(FullConfiguration settings)
	{
		this.settings = settings;
	}

	public bool TryRegister(IUnityObjectBase asset, IExportCollection collection, out IExportCollection result)
	{
		result = collection;

		if (!collection.Exportable || collection.Assets.Count() != 1)
		{
			return false;
		}

		if (!TryGetContentKey(asset, out string key))
		{
			return false;
		}

		if (!canonicalCollections.TryGetValue(key, out IExportCollection? canonical))
		{
			canonicalCollections.Add(key, collection);
			return false;
		}

		if (canonical is not ExportCollection canonicalExport)
		{
			return false;
		}

		IUnityObjectBase canonicalAsset = canonical.Assets.First();
		long exportId = canonical.GetExportID(null!, canonicalAsset);
		MetaPtr pointer = new(exportId, canonicalExport.GUID, canonicalExport.AssetExporter.ToExportType(canonicalAsset));
		result = new SingleRedirectExportCollection(asset, pointer);
		redirectedCount++;
		return true;
	}

	private bool TryGetContentKey(IUnityObjectBase asset, out string key)
	{
		switch (asset)
		{
			case ITextAsset text when text.Script_C49.Data.Length > 0:
				key = ComputeKey("TextAsset", asset.ClassID, text.Script_C49.Data);
				return true;

			case IMovieTexture movie when movie.MovieData_C152 is { Length: > 0 } movieData:
				key = ComputeKey("MovieTexture", asset.ClassID, movieData);
				return true;

			case IVideoClip video when TryGetVideoContent(video, out byte[]? videoData):
				{
					StringBuilder discriminator = new();
					AppendInvariant(discriminator, video.GetExtensionFromPath());
					AppendInvariant(discriminator, video.FrameCount);
					AppendInvariant(discriminator, video.FrameRate);
					AppendInvariant(discriminator, video.Width);
					AppendInvariant(discriminator, video.Height);
					AppendInvariant(discriminator, video.AudioChannelCount);
					AppendInvariant(discriminator, video.AudioSampleRate);
					AppendInvariant(discriminator, video.AudioLanguage);
					key = ComputeKey("VideoClip", asset.ClassID, videoData, discriminator.ToString());
					return true;
				}

			case IAudioClip audio when TryGetAudioContent(audio, out byte[]? audioData, out string? audioExtension):
				{
					StringBuilder discriminator = new();
					AppendInvariant(discriminator, audioExtension);
					AppendInvariant(discriminator, settings.ExportSettings.AudioExportFormat);
					AppendInvariant(discriminator, audio.P_3D);
					AppendInvariant(discriminator, audio.Ambisonic);
					AppendInvariant(discriminator, audio.CompressionFormat);
					AppendInvariant(discriminator, audio.LoadType);
					AppendInvariant(discriminator, audio.PreloadAudioData);
					AppendInvariant(discriminator, audio.Format);
					AppendInvariant(discriminator, audio.LoadInBackground);
					AppendInvariant(discriminator, audio.Stream);
					AppendInvariant(discriminator, audio.UseHardware);
					key = ComputeKey("AudioClip", asset.ClassID, audioData, discriminator.ToString());
					return true;
				}

			default:
				key = string.Empty;
				return false;
		}
	}

	private bool TryGetVideoContent(IVideoClip video, out byte[]? data)
	{
		data = null;
		return video.CheckIntegrity() && video.TryGetContent(out data) && data is { Length: > 0 };
	}

	private bool TryGetAudioContent(IAudioClip audio, out byte[]? data, out string? extension)
	{
		data = null;
		extension = null;
		if (!AudioClipExporter.IsSupportedExportFormat(settings.ExportSettings.AudioExportFormat))
		{
			return false;
		}

		if (!AudioClipDecoder.TryDecode(audio, out byte[]? decodedData, out string? decodedExtension, out _)
			|| decodedData is not { Length: > 0 }
			|| string.IsNullOrEmpty(decodedExtension))
		{
			return false;
		}

		if (settings.ExportSettings.AudioExportFormat == AudioExportFormat.PreferWav && decodedExtension == "ogg")
		{
			decodedData = AudioConverter.OggToWav(decodedData);
		}

		if (decodedData is not { Length: > 0 })
		{
			return false;
		}

		data = decodedData;
		extension = decodedExtension;
		return true;
	}

	private static void AppendInvariant(StringBuilder builder, object? value)
	{
		builder.Append(Convert.ToString(value, CultureInfo.InvariantCulture)).Append('|');
	}

	public static string ComputeKey(int classID, ReadOnlySpan<byte> data)
	{
		return ComputeKey("Legacy", classID, data);
	}

	public static string ComputeKey(string category, int classID, ReadOnlySpan<byte> data, string discriminator = "")
	{
		Span<byte> hash = stackalloc byte[32];
		SHA256.HashData(data, hash);
		return string.Concat(
			category,
			":",
			classID.ToString(CultureInfo.InvariantCulture),
			":",
			Convert.ToHexString(hash),
			":",
			discriminator);
	}

	public void LogSummary()
	{
		Logger.Info(LogCategory.Export, $"Asset deduplication redirected {redirectedCount} duplicate asset(s) to {canonicalCollections.Count} canonical content group(s)");
	}
}
