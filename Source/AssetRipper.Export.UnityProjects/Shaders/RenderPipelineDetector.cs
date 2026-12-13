using AssetRipper.Import.Structure.Assembly.Managers;

namespace AssetRipper.Export.UnityProjects.Shaders;

/// <summary>
/// Infers the render pipeline from the assemblies actually present in the
/// game. This keeps package migration tied to the exported project rather
/// than to a particular sample or Unity version.
/// </summary>
public static class RenderPipelineDetector
{
	public static RenderPipelineKind Detect(IAssemblyManager assemblyManager)
	{
		ArgumentNullException.ThrowIfNull(assemblyManager);

		HashSet<string> names = new(assemblyManager.GetAssemblies()
			.Select(assembly => assembly.Name?.ToString() ?? string.Empty), StringComparer.OrdinalIgnoreCase);

		if (names.Contains("Unity.RenderPipelines.Universal.Runtime"))
		{
			return RenderPipelineKind.URP;
		}
		if (names.Any(name => name.StartsWith("Unity.RenderPipelines.HighDefinition", StringComparison.OrdinalIgnoreCase)))
		{
			return RenderPipelineKind.HDRP;
		}
		if (names.Contains("Unity.RenderPipelines.Core.Runtime"))
		{
			return RenderPipelineKind.Unknown;
		}
		return RenderPipelineKind.BuiltIn;
	}
}
