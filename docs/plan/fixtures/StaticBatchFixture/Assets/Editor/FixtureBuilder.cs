using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class FixtureBuilder
{
	public static void Build()
	{
		const string scenePath = "Assets/StaticBatchScene.unity";
		const string materialPath = "Assets/BatchMaterial.mat";
		const string outputPath = "Builds/StaticBatchFixture.app";

		Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

		Material material = new Material(Shader.Find("Standard"))
		{
			name = "BatchMaterial"
		};
		AssetDatabase.CreateAsset(material, materialPath);

		for (int i = 0; i < 4; i++)
		{
			GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
			cube.name = $"BatchCube_{i}";
			cube.transform.position = new Vector3(i * 2f, 0f, 0f);
			cube.GetComponent<Renderer>().sharedMaterial = material;
			GameObjectUtility.SetStaticEditorFlags(cube, StaticEditorFlags.BatchingStatic);
		}

		EditorSceneManager.SaveScene(scene, scenePath);
		EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };

		PlayerSettings.companyName = "AssetRipper Fixtures";
		PlayerSettings.productName = "StaticBatchFixture";
		PlayerSettings.bundleVersion = "1.0.0";

		BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
		{
			scenes = new[] { scenePath },
			locationPathName = outputPath,
			target = BuildTarget.StandaloneOSX,
			options = BuildOptions.None
		});

		if (report.summary.result != BuildResult.Succeeded)
		{
			throw new System.Exception($"Fixture build failed: {report.summary.result}");
		}

		Debug.Log($"Static batch fixture built to {outputPath}");
	}

	public static void BuildWindowsDx12()
	{
		const string scenePath = "Assets/StaticBatchScene.unity";
		const string materialPath = "Assets/BatchMaterial.mat";
		const string outputPath = "Builds/StaticBatchFixture_Win64";

		Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

		Material material = new Material(Shader.Find("Standard"))
		{
			name = "BatchMaterial"
		};
		AssetDatabase.CreateAsset(material, materialPath);

		for (int i = 0; i < 4; i++)
		{
			GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
			cube.name = $"BatchCube_{i}";
			cube.transform.position = new Vector3(i * 2f, 0f, 0f);
			cube.GetComponent<Renderer>().sharedMaterial = material;
			GameObjectUtility.SetStaticEditorFlags(cube, StaticEditorFlags.BatchingStatic);
		}

		EditorSceneManager.SaveScene(scene, scenePath);
		EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };

		PlayerSettings.companyName = "AssetRipper Fixtures";
		PlayerSettings.productName = "StaticBatchFixture";
		PlayerSettings.bundleVersion = "1.0.0";

		PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
		PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[]
		{
			UnityEngine.Rendering.GraphicsDeviceType.Direct3D12,
		});

		BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
		{
			scenes = new[] { scenePath },
			locationPathName = outputPath,
			target = BuildTarget.StandaloneWindows64,
			options = BuildOptions.None
		});

		if (report.summary.result != BuildResult.Succeeded)
		{
			throw new System.Exception($"Windows fixture build failed: {report.summary.result}");
		}

		Debug.Log($"Windows DX12 fixture built to {outputPath}");
	}
}
