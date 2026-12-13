using System.Text.RegularExpressions;

namespace AssetRipper.Export.UnityProjects.Project;

public sealed record RuntimeCompatibilityFinding(string PatchId, string Path, int Line, string Text);

/// <summary>
/// Detects known illegal or risky decompiler output and runtime lookup strings
/// in exported C# scripts. This is a diagnostic scanner; it does not modify
/// scripts or assemblies.
/// </summary>
public static class RuntimeCompatibilityScanner
{
	private static readonly (string PatchId, Regex Pattern)[] Patterns =
	[
		("MirrorWeaverCS0507", new Regex(@"^\s*public\s+override\s+void\s+(?:Serialize|Deserialize)SyncVars\s*\(", RegexOptions.Multiline | RegexOptions.CultureInvariant)),
		("UniTaskParticleCallback", new Regex(@"OnParticleUpdateJobScheduled\s*\([^\)]", RegexOptions.Multiline | RegexOptions.CultureInvariant)),
		("SteamRestartAppIfNecessary", new Regex(@"RestartAppIfNecessary\s*\(", RegexOptions.Multiline | RegexOptions.CultureInvariant)),
		("FmodPlatformSettings", new Regex(@"Resources\.(?:Load|LoadAll)[^;]*FMODStudioSettings", RegexOptions.Multiline | RegexOptions.CultureInvariant)),
	];

	private static readonly Regex ReadonlyStructDeclaration = new(@"readonly\s+struct\s+([A-Za-z_][A-Za-z0-9_]*)", RegexOptions.Multiline | RegexOptions.CultureInvariant);

	public static IReadOnlyList<RuntimeCompatibilityFinding> ScanScript(
		string path,
		string text,
		IReadOnlyCollection<string>? knownPatches = null)
	{
		ArgumentNullException.ThrowIfNull(path);
		ArgumentNullException.ThrowIfNull(text);

		List<RuntimeCompatibilityFinding> findings = [];
		foreach ((string patchId, Regex pattern) in Patterns)
		{
			if (IsKnown(patchId, knownPatches))
			{
				AddMatches(findings, patchId, path, text, pattern);
			}
		}

		HashSet<string> readonlyStructNames = new(StringComparer.Ordinal);
		foreach (Match match in ReadonlyStructDeclaration.Matches(text))
		{
			readonlyStructNames.Add(match.Groups[1].Value);
		}
		if (IsKnown("ReadOnlyStructCS0191", knownPatches))
		{
			foreach (string typeName in readonlyStructNames)
			{
				Regex initializer = new(@"new\s+" + Regex.Escape(typeName) + @"\s*\{", RegexOptions.Multiline | RegexOptions.CultureInvariant);
				AddMatches(findings, "ReadOnlyStructCS0191", path, text, initializer);
			}
		}

		return findings;
	}

	private static bool IsKnown(string patchId, IReadOnlyCollection<string>? knownPatches)
	{
		return knownPatches is null
			|| knownPatches.Any(value => string.Equals(value, patchId, StringComparison.OrdinalIgnoreCase));
	}

	private static void AddMatches(List<RuntimeCompatibilityFinding> findings, string patchId, string path, string text, Regex pattern)
	{
		foreach (Match match in pattern.Matches(text))
		{
			int line = text.Count('\n', 0, match.Index) + 1;
			findings.Add(new RuntimeCompatibilityFinding(patchId, path, line, match.Value.Trim()));
		}
	}

	private static int Count(this string value, char target, int startIndex, int endIndex)
	{
		int count = 0;
		for (int i = startIndex; i < endIndex; i++)
		{
			if (value[i] == target)
			{
				count++;
			}
		}
		return count;
	}
}
