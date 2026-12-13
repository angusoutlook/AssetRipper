using AssetRipper.Export.UnityProjects.Shaders;

namespace AssetRipper.Export.UnityProjects.Project;

public sealed record ExportFixture(string Name, UnityVersion Version, RenderPipelineKind RenderPipeline, string Status);

/// <summary>
/// Fixture matrix from the improvement plan. "Pending" means the fixture has
/// not yet been validated end-to-end; entries are data, not capability claims.
/// </summary>
public static class ExportFixtureRegistry
{
	public static IReadOnlyList<ExportFixture> Fixtures { get; } =
	[
		new ExportFixture("StaticBatchFixture", new UnityVersion(2022, 3), RenderPipelineKind.Unknown, "Pending"),
		new ExportFixture("Unity2022.3/URP14", new UnityVersion(2022, 3), RenderPipelineKind.URP, "BaselinePending"),
		new ExportFixture("2021LTS/URP12", new UnityVersion(2021, 3), RenderPipelineKind.URP, "Pending"),
		new ExportFixture("2020LTS/URP10", new UnityVersion(2020, 3), RenderPipelineKind.URP, "Pending"),
		new ExportFixture("Unity6/URP17", new UnityVersion(6, 0), RenderPipelineKind.URP, "Pending"),
		new ExportFixture("BuiltInRenderPipeline", new UnityVersion(2022, 3), RenderPipelineKind.BuiltIn, "Pending"),
	];
}
