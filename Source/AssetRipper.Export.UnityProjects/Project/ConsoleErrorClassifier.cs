using System.Text.RegularExpressions;

namespace AssetRipper.Export.UnityProjects.Project;

public enum ConsoleErrorCategory
{
	ShaderCompile,
	CSharpCompile,
	DllNotFound,
	MissingScript,
	MaterialProperty,
	ExternalWhitelisted,
	Unknown,
}

/// <summary>
/// Classifies Unity Console lines so final fixture validation can separate
/// export defects from known external-environment noise.
/// </summary>
public static class ConsoleErrorClassifier
{
	private static readonly (ConsoleErrorCategory Category, Regex Pattern)[] Patterns =
	[
		(ConsoleErrorCategory.ShaderCompile, new Regex(@"Shader error|Shader compile", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
		(ConsoleErrorCategory.CSharpCompile, new Regex(@"\bCS\d{4}\b", RegexOptions.CultureInvariant)),
		(ConsoleErrorCategory.DllNotFound, new Regex(@"DllNotFoundException", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
		(ConsoleErrorCategory.MissingScript, new Regex(@"missing script|The script class can't be found", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
		(ConsoleErrorCategory.MaterialProperty, new Regex(@"doesn't have _Stencil|Material .* doesn't have", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
		(ConsoleErrorCategory.ExternalWhitelisted, new Regex(@"Steam.*(not running|initialization failed)|Grid Graph is not scanned|external service", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)),
	];

	public static ConsoleErrorCategory Classify(string line)
	{
		ArgumentNullException.ThrowIfNull(line);

		foreach ((ConsoleErrorCategory category, Regex pattern) in Patterns)
		{
			if (pattern.IsMatch(line))
			{
				return category;
			}
		}
		return ConsoleErrorCategory.Unknown;
	}
}
