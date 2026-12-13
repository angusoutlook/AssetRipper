using System.Text;
using System.Text.RegularExpressions;

namespace AssetRipper.Export.UnityProjects.Shaders;

/// <summary>
/// Rewrites serialized ShaderLab pass state for semantic UI/TMP categories.
/// Other categories, including legitimate stencil-only shadow passes, are kept unchanged.
/// </summary>
public static partial class SemanticPassStateRewriter
{
	public static string Rewrite(string state, ShaderCompatibilityInput input)
	{
		ArgumentNullException.ThrowIfNull(state);
		ArgumentNullException.ThrowIfNull(input);

		if (!RequiresRewrite(input))
		{
			return state;
		}

		string rewritten = ColorMaskZeroLine().Replace(state, match =>
		{
			string indent = match.Groups["indent"].Value;
			return input.Properties.ContainsKey("_ColorMask")
				? $"{indent}ColorMask [_ColorMask]"
				: match.Value;
		});

		if (!input.Properties.ContainsKey("_Stencil"))
		{
			return rewritten;
		}

		return StencilBlock().Replace(rewritten, match =>
		{
			string indent = match.Groups["indent"].Value;
			string childIndent = indent + "\t";
			StringBuilder builder = new();
			builder.Append(indent).Append("Stencil {\n");
			builder.Append(childIndent).Append("Ref [_Stencil]\n");
			AppendPropertyLine(builder, childIndent, "Comp", input, "_StencilComp");
			AppendPropertyLine(builder, childIndent, "Pass", input, "_StencilOp");
			AppendPropertyLine(builder, childIndent, "ReadMask", input, "_StencilReadMask");
			AppendPropertyLine(builder, childIndent, "WriteMask", input, "_StencilWriteMask");
			builder.Append(indent).Append('}');
			return builder.ToString();
		});
	}

	private static bool RequiresRewrite(ShaderCompatibilityInput input)
	{
		if (input.Kind is not (ShaderSemanticKind.UGUI or ShaderSemanticKind.TMPBitmap or ShaderSemanticKind.TMPSdf))
		{
			return false;
		}
		return input.Profile.ShaderCapabilities.Any(capability =>
			string.Equals(capability, "UGUIStencil", StringComparison.OrdinalIgnoreCase));
	}

	private static void AppendPropertyLine(StringBuilder builder, string indent, string keyword, ShaderCompatibilityInput input, string propertyName)
	{
		if (input.Properties.ContainsKey(propertyName))
		{
			builder.Append(indent).Append(keyword).Append(" [").Append(propertyName).Append("]\n");
		}
	}

	[GeneratedRegex(@"(?m)^(?<indent>[ \t]*)ColorMask 0[ \t]*$")]
	private static partial Regex ColorMaskZeroLine();

	[GeneratedRegex(@"(?ms)^(?<indent>[ \t]*)Stencil \{\n.*?^\k<indent>\}")]
	private static partial Regex StencilBlock();
}
