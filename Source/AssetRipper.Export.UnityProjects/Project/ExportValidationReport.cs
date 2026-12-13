using System.Text.RegularExpressions;

namespace AssetRipper.Export.UnityProjects.Project;

public sealed record ExportValidationResult(
	IReadOnlyDictionary<string, int> Counters,
	IReadOnlyList<string> Errors)
{
	public bool Passed => Errors.Count == 0;
}

/// <summary>
/// Static checks that can run immediately after export, before opening Unity.
/// These checks do not replace Unity Console validation; they catch the
/// deterministic regressions recorded in the improvement plan.
/// </summary>
public static class ExportValidator
{
	private static readonly Regex MissingScriptPointer = new(@"m_Script:\s*\{fileID:\s*0\b", RegexOptions.CultureInvariant);
	private static readonly Regex MissingShaderPointer = new(@"m_Shader:\s*\{fileID:\s*0\b", RegexOptions.CultureInvariant);

	public static ExportValidationResult Validate(FileSystem fileSystem, string projectRoot, IReadOnlyCollection<string> migratableAssemblyNames)
	{
		ArgumentNullException.ThrowIfNull(fileSystem);
		ArgumentNullException.ThrowIfNull(projectRoot);
		ArgumentNullException.ThrowIfNull(migratableAssemblyNames);

		Dictionary<string, int> counters = new(StringComparer.Ordinal)
		{
			["ShaderFiles"] = 0,
			["ActiveProgramDirectives"] = 0,
			["DummyShaderMarkers"] = 0,
			["WhiteFallbackReturns"] = 0,
			["MissingScriptPointers"] = 0,
			["MissingShaderPointers"] = 0,
			["MigratablePluginResidue"] = 0,
			["AsmdefDllNameConflicts"] = 0,
		};

		string assetsDirectory = fileSystem.Path.Join(projectRoot, "Assets");
		if (fileSystem.Directory.Exists(assetsDirectory))
		{
			foreach (string path in fileSystem.Directory.EnumerateFiles(assetsDirectory, "*", SearchOption.AllDirectories))
			{
				switch (fileSystem.Path.GetExtension(path).ToLowerInvariant())
				{
					case ".shader":
						InspectShader(fileSystem, path, counters);
						break;
					case ".unity":
					case ".prefab":
					case ".asset":
					case ".mat":
					case ".anim":
					case ".controller":
						InspectYaml(fileSystem, path, counters);
						break;
				}
			}
		}

		InspectPlugins(fileSystem, assetsDirectory, migratableAssemblyNames, counters);

		List<string> errors = [];
		if (counters["ActiveProgramDirectives"] > 0)
		{
			errors.Add("Active ShaderLab contains Program/GpuProgramID directives.");
		}
		if (counters["DummyShaderMarkers"] > 0)
		{
			errors.Add("Dummy shader exporter markers remain.");
		}
		if (counters["WhiteFallbackReturns"] > 0)
		{
			errors.Add("White fallback fragment returns remain.");
		}
		if (counters["MissingScriptPointers"] > 0)
		{
			errors.Add("Missing script pointers remain.");
		}
		if (counters["MissingShaderPointers"] > 0)
		{
			errors.Add("Missing shader pointers remain.");
		}
		if (counters["MigratablePluginResidue"] > 0)
		{
			errors.Add("Migratable official Player DLLs remain in Assets/Plugins.");
		}
		if (counters["AsmdefDllNameConflicts"] > 0)
		{
			errors.Add("Assembly definition and DLL filename conflicts remain.");
		}

		return new ExportValidationResult(counters, errors);
	}

	private static void InspectShader(FileSystem fileSystem, string path, Dictionary<string, int> counters)
	{
		counters["ShaderFiles"]++;
		foreach (string line in ReadLines(fileSystem, path))
		{
			string trimmed = line.TrimStart();
			if (trimmed.StartsWith("//", StringComparison.Ordinal))
			{
				continue;
			}
			if (trimmed.Contains("Program \"", StringComparison.Ordinal) || trimmed.Contains("GpuProgramID", StringComparison.Ordinal))
			{
				counters["ActiveProgramDirectives"]++;
			}
			if (trimmed.Contains("return fixed4(1, 1, 1, 1)", StringComparison.Ordinal))
			{
				counters["WhiteFallbackReturns"]++;
			}
			if (line.Contains("//DummyShaderTextExporter", StringComparison.Ordinal))
			{
				counters["DummyShaderMarkers"]++;
			}
		}
	}

	private static void InspectYaml(FileSystem fileSystem, string path, Dictionary<string, int> counters)
	{
		foreach (string line in ReadLines(fileSystem, path))
		{
			if (MissingScriptPointer.IsMatch(line))
			{
				counters["MissingScriptPointers"]++;
			}
			if (MissingShaderPointer.IsMatch(line))
			{
				counters["MissingShaderPointers"]++;
			}
		}
	}

	private static void InspectPlugins(FileSystem fileSystem, string assetsDirectory, IReadOnlyCollection<string> migratableAssemblyNames, Dictionary<string, int> counters)
	{
		string pluginsDirectory = fileSystem.Path.Join(assetsDirectory, "Plugins");
		if (!fileSystem.Directory.Exists(pluginsDirectory))
		{
			return;
		}

		HashSet<string> dllNames = new(StringComparer.OrdinalIgnoreCase);
		HashSet<string> asmdefNames = new(StringComparer.OrdinalIgnoreCase);
		foreach (string path in fileSystem.Directory.EnumerateFiles(pluginsDirectory, "*", SearchOption.AllDirectories))
		{
			string extension = fileSystem.Path.GetExtension(path).ToLowerInvariant();
			string name = fileSystem.Path.GetFileNameWithoutExtension(path);
			if (extension == ".dll")
			{
				dllNames.Add(name);
				if (migratableAssemblyNames.Contains(name))
				{
					counters["MigratablePluginResidue"]++;
				}
			}
			else if (extension == ".asmdef")
			{
				asmdefNames.Add(name);
			}
		}

		foreach (string name in dllNames)
		{
			if (asmdefNames.Contains(name))
			{
				counters["AsmdefDllNameConflicts"]++;
			}
		}
	}

	private static IEnumerable<string> ReadLines(FileSystem fileSystem, string path)
	{
		try
		{
			return fileSystem.File.ReadAllText(path).Split('\n');
		}
		catch (IOException)
		{
			return [];
		}
		catch (UnauthorizedAccessException)
		{
			return [];
		}
	}
}
