using AssetRipper.Assets;
using AssetRipper.SourceGenerated.Classes.ClassID_1008;
using AssetRipper.SourceGenerated.Classes.ClassID_72;

namespace AssetRipper.Export.UnityProjects.Shaders;

public sealed class ComputeShaderExportCollection : AssetExportCollection<IComputeShader>
{
	public ComputeShaderExportCollection(IAssetExporter assetExporter, IComputeShader asset) : base(assetExporter, asset)
	{
	}

	protected override string GetExportExtension(IUnityObjectBase asset) => "compute";

	protected override IUnityObjectBase CreateImporter(IExportContainer container)
	{
		IComputeShaderImporter importer = ComputeShaderImporter.Create(container.File, container.ExportVersion);
		if (importer.Has_AssetBundleName_R() && Asset.AssetBundleName is not null)
		{
			importer.AssetBundleName_R = Asset.AssetBundleName;
		}
		return importer;
	}
}
