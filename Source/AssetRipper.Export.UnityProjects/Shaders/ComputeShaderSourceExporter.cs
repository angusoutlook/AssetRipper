using AssetRipper.Assets;
using AssetRipper.SourceGenerated.Classes.ClassID_72;
using System.Text;

namespace AssetRipper.Export.UnityProjects.Shaders;

/// <summary>
/// Exports compute shaders that contain recoverable HLSL source as .compute text files.
/// Assets without source fall through to the normal YAML exporter.
/// </summary>
public sealed class ComputeShaderSourceExporter : BinaryAssetExporter
{
	public override bool TryCreateCollection(IUnityObjectBase asset, [NotNullWhen(true)] out IExportCollection? exportCollection)
	{
		if (asset is IComputeShader computeShader && TryGetSource(computeShader, out _))
		{
			exportCollection = new ComputeShaderExportCollection(this, computeShader);
			return true;
		}

		exportCollection = null;
		return false;
	}

	public override bool Export(IExportContainer container, IUnityObjectBase asset, string path, FileSystem fileSystem)
	{
		if (asset is not IComputeShader computeShader || !TryGetSource(computeShader, out string? source))
		{
			return false;
		}

		fileSystem.File.WriteAllBytes(path, UTF8.GetBytes(source));
		return true;
	}

	public static bool TryGetSource(IComputeShader computeShader, [NotNullWhen(true)] out string? source)
	{
		source = null;
		if (!computeShader.Has_CompilationContext())
		{
			return false;
		}

		source = computeShader.CompilationContext.Source?.String;
		return IsValidSource(source);
	}

	public static bool IsValidSource(string? source)
	{
		return !string.IsNullOrWhiteSpace(source)
			&& source!.Contains("#pragma kernel", StringComparison.Ordinal);
	}

	private static readonly UTF8Encoding UTF8 = new(false);
}
