using AssetRipper.Export.Configuration;
using AssetRipper.Export.UnityProjects.Shaders;
using AssetRipper.Processing;

namespace AssetRipper.Export.UnityProjects.Project;

public class PackageManifestPostExporter : IPostExporter
{
	public void DoPostExport(GameData gameData, FullConfiguration settings, FileSystem fileSystem)
	{
		string packagesDirectory = fileSystem.Path.Join(settings.ProjectRootPath, "Packages");
		fileSystem.Directory.Create(packagesDirectory);
		string path = fileSystem.Path.Join(packagesDirectory, "manifest.json");
		using Stream stream = fileSystem.File.Create(path);
		CreateManifest(settings.Version, RenderPipelineDetector.Detect(gameData.AssemblyManager)).Save(stream);
	}

	protected virtual PackageManifest CreateManifest(UnityVersion version, RenderPipelineKind renderPipeline)
	{
		PackageManifest manifest = PackageManifest.CreateDefault(version);
		UnityVersionProfile profile = UnityVersionProfile.Create(version, renderPipeline);
		foreach ((string packageName, string packageVersion) in profile.PackageSet)
		{
			manifest.Dependencies.TryAdd(packageName, packageVersion);
		}
		return manifest;
	}
}
