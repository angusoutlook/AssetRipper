using System.Reflection;
using AssetRipper.SerializationLogic;

namespace AssetRipper.Tests;

/// <summary>
/// Unity 2022.2+ introduced UnityEngine.RenderingLayerMask, a value type that
/// serializes a private uint m_Bits field without [SerializeField]. If it is not
/// treated like the legacy LayerMask engine struct, the field is filtered out and
/// URP MonoBehaviours (DecalProjector, UniversalAdditionalLightData, etc.) read
/// 4/8 bytes short and the whole component is discarded.
/// </summary>
public class RenderingLayerMaskSerializationTests
{
	[Test]
	public async Task EngineValueTypeListsIncludeRenderingLayerMask()
	{
		Type predicates = typeof(FieldSerializer).Assembly.GetType("AssetRipper.SerializationLogic.EngineTypePredicates")!;

		HashSet<string> shouldHaveSerializable = (HashSet<string>)predicates
			.GetField("TypesThatShouldHaveHadSerializableAttribute", BindingFlags.NonPublic | BindingFlags.Static)!
			.GetValue(null)!;
		string[] serializableStructs = (string[])predicates
			.GetField("serializableStructs", BindingFlags.NonPublic | BindingFlags.Static)!
			.GetValue(null)!;

		await Assert.That(shouldHaveSerializable.Contains("LayerMask")).IsTrue();
		await Assert.That(shouldHaveSerializable.Contains("RenderingLayerMask")).IsTrue();
		await Assert.That(serializableStructs).Contains("UnityEngine.RenderingLayerMask");
	}
}
