using AssetRipper.Import.Structure.Assembly.TypeTrees;
using AssetRipper.Primitives;
using AssetRipper.SourceGenerated;

namespace AssetRipper.Tests;

/// <summary>
/// Tests for Unity 6000.3 PlayerSettings type tree compatibility. This class id is
/// the only engine asset that is read from the embedded Tpk, and 6000.3.25 added
/// three thermal-state fields that are missing from the 6000.3.11 layout in Tpk.
/// </summary>
public class PlayerSettingsTypeTreeTests
{
	private const ClassIDType PlayerSettings = (ClassIDType)129;

	[Test]
	public async Task Unity63PlayerSettingsGetsThermalStateFields()
	{
		UnityVersion version = new(6000, 3, 25, UnityVersionType.Final, 1);
		bool found = TypeTreeNodeStruct.TryMakeFromTpk(PlayerSettings, version, out TypeTreeNodeStruct releaseTree, out TypeTreeNodeStruct editorTree);

		await Assert.That(found).IsTrue();
		await Assert.That(HasField(releaseTree, "adjustIOSFPSUsingThermalState")).IsTrue();
		await Assert.That(HasField(releaseTree, "thermalStateSeriousIOSFPS")).IsTrue();
		await Assert.That(HasField(releaseTree, "thermalStateCriticalIOSFPS")).IsTrue();
		await Assert.That(HasField(editorTree, "adjustIOSFPSUsingThermalState")).IsTrue();
		await Assert.That(releaseTree.Count).IsEqualTo(179);
	}

	[Test]
	public async Task ThermalStateFieldsAreInsertedAfterPreserveFramebufferAlpha()
	{
		UnityVersion version = new(6000, 3, 25, UnityVersionType.Final, 1);
		TypeTreeNodeStruct.TryMakeFromTpk(PlayerSettings, version, out TypeTreeNodeStruct tree, out _);

		int preserveIndex = -1;
		int thermalIndex = -1;
		for (int i = 0; i < tree.Count; i++)
		{
			if (tree[i].Name == "preserveFramebufferAlpha")
			{
				preserveIndex = i;
			}
			else if (tree[i].Name == "adjustIOSFPSUsingThermalState")
			{
				thermalIndex = i;
			}
		}

		await Assert.That(preserveIndex).IsGreaterThanOrEqualTo(0);
		await Assert.That(thermalIndex).IsEqualTo(preserveIndex + 1);
	}

	[Test]
	public async Task OtherVersionsDoNotGetThermalStateFields()
	{
		foreach (UnityVersion version in new[]
		{
			new UnityVersion(2022, 3, 62, UnityVersionType.Final, 1),
			new UnityVersion(6000, 0, 60, UnityVersionType.Final, 1),
			new UnityVersion(6000, 2, 8, UnityVersionType.Final, 1),
			new UnityVersion(6000, 4, 0, UnityVersionType.Final, 1),
		})
		{
			bool found = TypeTreeNodeStruct.TryMakeFromTpk(PlayerSettings, version, out TypeTreeNodeStruct tree, out _);
			await Assert.That(found).IsTrue();
			await Assert.That(HasField(tree, "adjustIOSFPSUsingThermalState")).IsFalse();
		}
	}

	[Test]
	public async Task OtherClassesAreNotPatched()
	{
		UnityVersion version = new(6000, 3, 25, UnityVersionType.Final, 1);
		// Texture2D class id 28 has its own layout and must not gain PlayerSettings fields.
		TypeTreeNodeStruct.TryMakeFromTpk((ClassIDType)28, version, out TypeTreeNodeStruct tree, out _);
		await Assert.That(HasField(tree, "adjustIOSFPSUsingThermalState")).IsFalse();
	}

	private static bool HasField(TypeTreeNodeStruct tree, string name)
	{
		foreach (TypeTreeNodeStruct child in tree.SubNodes)
		{
			if (child.Name == name)
			{
				return true;
			}
		}
		return false;
	}
}
