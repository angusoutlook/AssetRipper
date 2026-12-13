using AssetRipper.Export.Configuration;
using AssetRipper.Export.UnityProjects.Shaders;
using AssetRipper.Processing;
using System.Text;

namespace AssetRipper.Export.UnityProjects.Project;

/// <summary>
/// Writes a report describing which assemblies were replaced by official
/// packages, which official DLLs were intentionally kept, and which DLLs were
/// treated as third-party dependencies.
/// </summary>
public sealed class OfficialPackageMigrationReportExporter : IPostExporter
{
	public void DoPostExport(GameData gameData, FullConfiguration settings, FileSystem fileSystem)
	{
		ArgumentNullException.ThrowIfNull(gameData);
		ArgumentNullException.ThrowIfNull(settings);
		ArgumentNullException.ThrowIfNull(fileSystem);

		UnityVersionProfile profile = UnityVersionProfile.Create(settings.Version, RenderPipelineDetector.Detect(gameData.AssemblyManager));
		if (profile.PackageSet.Count == 0)
		{
			return;
		}

		List<string> migratable = [];
		List<string> whitelist = [];
		List<string> thirdParty = [];
		foreach (string assemblyName in gameData.AssemblyManager.GetAssemblies()
			.Select(assembly => assembly.Name?.ToString() ?? string.Empty)
			.Where(name => !string.IsNullOrEmpty(name))
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.OrderBy(name => name, StringComparer.OrdinalIgnoreCase))
		{
			switch (OfficialPackageMigration.GetDisposition(assemblyName))
			{
				case OfficialAssemblyDisposition.MigratableOfficialPlayer:
					migratable.Add(assemblyName);
					break;
				case OfficialAssemblyDisposition.OfficialWhitelist:
					whitelist.Add(assemblyName);
					break;
				default:
					thirdParty.Add(assemblyName);
					break;
			}
		}

		StringBuilder builder = new();
		builder.AppendLine($"Unity version profile: {profile.Version} ({profile.RenderPipeline})");
		builder.AppendLine();
		builder.AppendLine("Packages added to manifest:");
		foreach ((string packageName, string packageVersion) in profile.PackageSet.OrderBy(entry => entry.Key, StringComparer.OrdinalIgnoreCase))
		{
			builder.AppendLine($"  {packageName}@{packageVersion}");
		}
		builder.AppendLine();
		AppendSection(builder, "Migratable official Player assemblies (not written to Assets/Plugins)", migratable);
		AppendSection(builder, "Official whitelist assemblies (kept)", whitelist);
		AppendSection(builder, "Third-party assemblies (kept)", thirdParty);

		fileSystem.Directory.Create(settings.AuxiliaryFilesPath);
		string path = fileSystem.Path.Join(settings.AuxiliaryFilesPath, "official-package-migration-report.txt");
		fileSystem.File.WriteAllText(path, builder.ToString());
	}

	private static void AppendSection(StringBuilder builder, string title, IReadOnlyList<string> entries)
	{
		builder.AppendLine($"{title} ({entries.Count}):");
		foreach (string entry in entries)
		{
			builder.AppendLine($"  {entry}");
		}
		builder.AppendLine();
	}
}
