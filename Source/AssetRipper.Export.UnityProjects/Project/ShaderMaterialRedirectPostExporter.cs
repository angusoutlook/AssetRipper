using AssetRipper.Export.Configuration;
using AssetRipper.Export.UnityProjects.Shaders;
using AssetRipper.Processing;
using System.Text;

namespace AssetRipper.Export.UnityProjects.Project;

/// <summary>
/// Redirects exported ShaderGraph/sprite materials to official package shaders
/// when the active version profile has verified package shader mappings.
/// </summary>
public sealed class ShaderMaterialRedirectPostExporter : IPostExporter
{
	public void DoPostExport(GameData gameData, FullConfiguration settings, FileSystem fileSystem)
	{
		ArgumentNullException.ThrowIfNull(gameData);
		ArgumentNullException.ThrowIfNull(settings);
		ArgumentNullException.ThrowIfNull(fileSystem);

		UnityVersionProfile profile = UnityVersionProfile.Create(settings.Version, RenderPipelineDetector.Detect(gameData.AssemblyManager));
		if (profile.PackageShaderRedirects.Count == 0)
		{
			return;
		}

		string assetsDirectory = fileSystem.Path.Join(settings.ProjectRootPath, "Assets");
		IReadOnlyDictionary<string, string> shaderNames = ShaderMaterialRedirect.CollectShaderNames(fileSystem, assetsDirectory);
		if (shaderNames.Count == 0)
		{
			return;
		}

		Dictionary<string, int> redirected = new(StringComparer.Ordinal);
		foreach (string materialPath in fileSystem.Directory.EnumerateFiles(assetsDirectory, "*.mat", SearchOption.AllDirectories))
		{
			string text = fileSystem.File.ReadAllText(materialPath);
			if (!ShaderMaterialRedirect.TryRewriteMaterial(text, shaderNames, profile, out string rewritten, out string? sourceShaderName))
			{
				continue;
			}

			fileSystem.File.WriteAllText(materialPath, rewritten);
			string key = sourceShaderName ?? "<unknown>";
			redirected.TryGetValue(key, out int count);
			redirected[key] = count + 1;
		}

		StringBuilder builder = new();
		builder.AppendLine($"Shader material redirects ({redirected.Values.Sum()}):");
		foreach ((string shaderName, int count) in redirected.OrderBy(entry => entry.Key, StringComparer.Ordinal))
		{
			builder.AppendLine($"  {shaderName}: {count}");
		}
		builder.AppendLine();
		fileSystem.Directory.Create(settings.AuxiliaryFilesPath);
		string reportPath = fileSystem.Path.Join(settings.AuxiliaryFilesPath, "shader-material-redirect-report.txt");
		fileSystem.File.WriteAllText(reportPath, builder.ToString());
	}
}
