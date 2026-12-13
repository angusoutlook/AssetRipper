using System.Text.RegularExpressions;

namespace AssetRipper.Export.UnityProjects.Project;

/// <summary>
/// Generic, read-only diagnostics for exported assets. These helpers report
/// serialized values and source patterns; they never rewrite game-specific paths.
/// </summary>
public static partial class RuntimeAssetDiagnostics
{
	public static IReadOnlyList<string> FindFmodBankPaths(string text)
	{
		ArgumentNullException.ThrowIfNull(text);

		List<string> paths = [];
		foreach (string value in SourceBankPath().Matches(text).Select(match => match.Groups["value"].Value.Trim()))
		{
			if (value.Length > 0)
			{
				paths.Add(value);
			}
		}
		foreach (string value in BuildDirectory().Matches(text).Select(match => match.Groups["value"].Value.Trim()))
		{
			if (value.Length > 0)
			{
				paths.Add(value);
			}
		}
		return paths.Distinct(StringComparer.Ordinal).ToArray();
	}

	public static bool HasUnderlineGlyphMapping(string text)
	{
		ArgumentNullException.ThrowIfNull(text);
		return text.Contains("m_CharacterTable:", StringComparison.Ordinal)
			&& UnicodeUnderline().IsMatch(text);
	}

	public static bool IsTmpFontAsset(string text)
	{
		ArgumentNullException.ThrowIfNull(text);
		return text.Contains("m_CharacterTable:", StringComparison.Ordinal)
			&& text.Contains("m_AtlasTextures:", StringComparison.Ordinal);
	}

	public static IReadOnlyList<string> FindNativeImports(string text)
	{
		ArgumentNullException.ThrowIfNull(text);

		return NativeImport()
			.Matches(text)
			.Select(match => match.Groups["name"].Value)
			.Where(name => name.Length > 0)
			.Distinct(StringComparer.Ordinal)
			.ToArray();
	}

	[GeneratedRegex(@"(?m)^\s*sourceBankPath:\s*(?<value>.+?)\s*$")]
	private static partial Regex SourceBankPath();

	[GeneratedRegex(@"(?m)^\s*BuildDirectory:\s*(?<value>.+?)\s*$")]
	private static partial Regex BuildDirectory();

	[GeneratedRegex(@"(?m)^\s*m_Unicode:\s*95\s*$")]
	private static partial Regex UnicodeUnderline();

	[GeneratedRegex(@"\[\s*(?:[A-Za-z_][A-Za-z0-9_.]*\.)?(?:DllImport|LibraryImport)(?:Attribute)?\s*\(\s*""(?<name>[^""]+)""")]
	private static partial Regex NativeImport();
}
