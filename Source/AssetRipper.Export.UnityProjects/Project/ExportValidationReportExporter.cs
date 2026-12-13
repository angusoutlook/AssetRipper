using AssetRipper.Export.Configuration;
using AssetRipper.Processing;
using System.Text;

namespace AssetRipper.Export.UnityProjects.Project;

/// <summary>
/// Writes deterministic export-time validation results and the fixture matrix
/// status to AuxiliaryFiles.
/// </summary>
public sealed class ExportValidationReportExporter : IPostExporter
{
	public void DoPostExport(GameData gameData, FullConfiguration settings, FileSystem fileSystem)
	{
		ArgumentNullException.ThrowIfNull(settings);
		ArgumentNullException.ThrowIfNull(fileSystem);

		ExportValidationResult result = ExportValidator.Validate(
			fileSystem,
			settings.ProjectRootPath,
			OfficialPackageMigration.MigratableAssemblyNames);

		StringBuilder builder = new();
		builder.AppendLine("Export validation report");
		builder.AppendLine($"Passed: {result.Passed}");
		builder.AppendLine();
		builder.AppendLine("Counters:");
		foreach ((string name, int count) in result.Counters.OrderBy(entry => entry.Key, StringComparer.Ordinal))
		{
			builder.AppendLine($"  {name}: {count}");
		}
		builder.AppendLine();
		builder.AppendLine($"Errors ({result.Errors.Count}):");
		foreach (string error in result.Errors)
		{
			builder.AppendLine($"  {error}");
		}
		builder.AppendLine();
		builder.AppendLine("Fixture matrix:");
		foreach (ExportFixture fixture in ExportFixtureRegistry.Fixtures)
		{
			builder.AppendLine($"  {fixture.Name}: {fixture.Version} / {fixture.RenderPipeline} / {fixture.Status}");
		}
		builder.AppendLine();
		builder.AppendLine("Unity Console validation is still required. Use ConsoleErrorClassifier to separate export defects from whitelisted external errors.");

		fileSystem.Directory.Create(settings.AuxiliaryFilesPath);
		string path = fileSystem.Path.Join(settings.AuxiliaryFilesPath, "export-validation-report.txt");
		fileSystem.File.WriteAllText(path, builder.ToString());
	}
}
