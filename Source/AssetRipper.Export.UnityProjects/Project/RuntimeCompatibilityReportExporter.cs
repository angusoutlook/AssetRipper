using AssetRipper.Export.Configuration;
using AssetRipper.Processing;
using AssetRipper.Export.UnityProjects.Shaders;
using System.Text;

namespace AssetRipper.Export.UnityProjects.Project;

/// <summary>
/// Writes a report with known runtime patch instructions, detected decompiler
/// patterns, and the presence of native plugins / StreamingAssets files that
/// AssetRipper does not copy from the original game bundle.
/// </summary>
public sealed class RuntimeCompatibilityReportExporter : IPostExporter
{
	public void DoPostExport(GameData gameData, FullConfiguration settings, FileSystem fileSystem)
	{
		ArgumentNullException.ThrowIfNull(settings);
		ArgumentNullException.ThrowIfNull(fileSystem);

		StringBuilder builder = new();
		builder.AppendLine("Runtime compatibility report");
		builder.AppendLine();

		AppendPatchRegistry(builder);
		UnityVersionProfile profile = UnityVersionProfile.Create(settings.Version, RenderPipelineDetector.Detect(gameData.AssemblyManager));
		AppendScriptFindings(builder, settings, fileSystem, profile);
		AppendFmodBankPathDiagnostics(builder, settings, fileSystem);
		AppendTmpUnderlineDiagnostics(builder, settings, fileSystem);
		AppendNativeImportDiagnostics(builder, settings, fileSystem);
		AppendAssetInventory(builder, settings, fileSystem, "Assets/Plugins", [".bundle", ".dylib", ".so", ".dll"]);
		AppendAssetInventory(builder, settings, fileSystem, "Assets/StreamingAssets", null);

		fileSystem.Directory.Create(settings.AuxiliaryFilesPath);
		string path = fileSystem.Path.Join(settings.AuxiliaryFilesPath, "runtime-compatibility-report.txt");
		fileSystem.File.WriteAllText(path, builder.ToString());
	}

	private static void AppendPatchRegistry(StringBuilder builder)
	{
		builder.AppendLine($"Known patches ({RuntimePatchRegistry.Patches.Count}):");
		foreach (RuntimePatch patch in RuntimePatchRegistry.Patches)
		{
			builder.AppendLine($"  [{patch.Id}]");
			builder.AppendLine($"    target: {patch.Target}");
			builder.AppendLine($"    source: {patch.Source}");
			builder.AppendLine($"    reason: {patch.Reason}");
			builder.AppendLine($"    replay: {patch.Replay}");
			builder.AppendLine($"    undo: {patch.Undo}");
			builder.AppendLine($"    lost on re-export: {patch.LostOnReexport}");
		}
		builder.AppendLine();
	}

	private static void AppendScriptFindings(StringBuilder builder, FullConfiguration settings, FileSystem fileSystem, UnityVersionProfile profile)
	{
		string scriptsDirectory = fileSystem.Path.Join(settings.ProjectRootPath, "Assets", "Scripts");
		List<RuntimeCompatibilityFinding> findings = [];
		if (fileSystem.Directory.Exists(scriptsDirectory))
		{
			foreach (string path in fileSystem.Directory.EnumerateFiles(scriptsDirectory, "*.cs", SearchOption.AllDirectories))
			{
				string text;
				try
				{
					text = fileSystem.File.ReadAllText(path);
				}
				catch (IOException)
				{
					continue;
				}
				catch (UnauthorizedAccessException)
				{
					continue;
				}
				findings.AddRange(RuntimeCompatibilityScanner.ScanScript(path, text, profile.KnownPatches));
			}
		}

		builder.AppendLine($"Detected decompiler/runtime patterns ({findings.Count}):");
		foreach (RuntimeCompatibilityFinding finding in findings.OrderBy(f => f.Path, StringComparer.Ordinal).ThenBy(f => f.Line))
		{
			builder.AppendLine($"  {finding.PatchId}: {finding.Path}:{finding.Line}: {finding.Text}");
		}
		builder.AppendLine();
	}

	private static void AppendFmodBankPathDiagnostics(StringBuilder builder, FullConfiguration settings, FileSystem fileSystem)
	{
		string assetsDirectory = settings.AssetsPath;
		List<string> paths = [];
		if (fileSystem.Directory.Exists(assetsDirectory))
		{
			foreach (string path in fileSystem.Directory.EnumerateFiles(assetsDirectory, "*.asset", SearchOption.AllDirectories))
			{
				string text = fileSystem.File.ReadAllText(path);
				paths.AddRange(RuntimeAssetDiagnostics.FindFmodBankPaths(text));
			}
		}

		builder.AppendLine($"FMOD bank path values ({paths.Count}):");
		foreach (string path in paths.OrderBy(path => path, StringComparer.Ordinal))
		{
			string projectPath = fileSystem.Path.Join(settings.ProjectRootPath, path);
			string streamingPath = fileSystem.Path.Join(assetsDirectory, "StreamingAssets", path);
			builder.AppendLine($"  {path} | project={fileSystem.Directory.Exists(projectPath)} | streaming={fileSystem.Directory.Exists(streamingPath)}");
		}
		builder.AppendLine();
	}

	private static void AppendTmpUnderlineDiagnostics(StringBuilder builder, FullConfiguration settings, FileSystem fileSystem)
	{
		string assetsDirectory = settings.AssetsPath;
		List<string> missing = [];
		if (fileSystem.Directory.Exists(assetsDirectory))
		{
			foreach (string path in fileSystem.Directory.EnumerateFiles(assetsDirectory, "*.asset", SearchOption.AllDirectories))
			{
				string text = fileSystem.File.ReadAllText(path);
				if (RuntimeAssetDiagnostics.IsTmpFontAsset(text) && !RuntimeAssetDiagnostics.HasUnderlineGlyphMapping(text))
				{
					missing.Add(path);
				}
			}
		}

		builder.AppendLine($"TMP font assets missing underline glyph mapping ({missing.Count}):");
		foreach (string path in missing.OrderBy(path => path, StringComparer.Ordinal))
		{
			builder.AppendLine($"  {path}");
		}
		builder.AppendLine();
	}

	private static void AppendNativeImportDiagnostics(StringBuilder builder, FullConfiguration settings, FileSystem fileSystem)
	{
		string scriptsDirectory = fileSystem.Path.Join(settings.ProjectRootPath, "Assets", "Scripts");
		string pluginsDirectory = fileSystem.Path.Join(settings.ProjectRootPath, "Assets", "Plugins");
		HashSet<string> pluginNames = new(StringComparer.OrdinalIgnoreCase);
		if (fileSystem.Directory.Exists(pluginsDirectory))
		{
			foreach (string path in fileSystem.Directory.EnumerateFiles(pluginsDirectory, "*", SearchOption.AllDirectories))
			{
				pluginNames.Add(fileSystem.Path.GetFileNameWithoutExtension(path));
			}
		}

		List<string> missing = [];
		if (fileSystem.Directory.Exists(scriptsDirectory))
		{
			foreach (string path in fileSystem.Directory.EnumerateFiles(scriptsDirectory, "*.cs", SearchOption.AllDirectories))
			{
				string text = fileSystem.File.ReadAllText(path);
				foreach (string name in RuntimeAssetDiagnostics.FindNativeImports(text))
				{
					if (!pluginNames.Contains(name))
					{
						missing.Add($"{name} | {path}");
					}
				}
			}
		}

		builder.AppendLine($"Native imports without matching plugin name ({missing.Count}):");
		foreach (string entry in missing.OrderBy(entry => entry, StringComparer.Ordinal))
		{
			builder.AppendLine($"  {entry}");
		}
		builder.AppendLine();
	}

	private static void AppendAssetInventory(StringBuilder builder, FullConfiguration settings, FileSystem fileSystem, string relativeDirectory, IReadOnlyCollection<string>? includedExtensions)
	{
		string directory = fileSystem.Path.Join(settings.ProjectRootPath, relativeDirectory);
		List<string> files = [];
		if (fileSystem.Directory.Exists(directory))
		{
			foreach (string path in fileSystem.Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories))
			{
				string extension = fileSystem.Path.GetExtension(path).ToLowerInvariant();
				if (includedExtensions is null || includedExtensions.Contains(extension))
				{
					files.Add(path);
				}
			}
		}

		builder.AppendLine($"{relativeDirectory} discovered files ({files.Count}):");
		foreach (string path in files.OrderBy(path => path, StringComparer.Ordinal))
		{
			builder.AppendLine($"  {path}");
		}
		builder.AppendLine();
	}
}
