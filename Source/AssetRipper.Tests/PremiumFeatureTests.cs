using AssetRipper.Export.Modules.Shaders.Handlers;
using AssetRipper.Export.UnityProjects.Deduplication;
using AssetRipper.Export.UnityProjects.Shaders;
using AssetRipper.Processing;
using AssetRipper.Processing.Configuration;
using AssetRipper.SourceGenerated.Extensions;
using AssetRipper.SourceGenerated.Subclasses.StaticBatchInfo;
using System.Globalization;
using System.Text;

namespace AssetRipper.Tests;

public class PremiumFeatureTests
{
	[Test]
	public async Task DedupKeyIsStableForIdenticalContent()
	{
		byte[] first = [1, 2, 3, 4];
		byte[] second = [1, 2, 3, 4];

		string firstKey = AssetDeduplicationRegistry.ComputeKey(49, first);
		string secondKey = AssetDeduplicationRegistry.ComputeKey(49, second);

		await Assert.That(firstKey).IsEqualTo(secondKey);
		await Assert.That(firstKey.StartsWith("Legacy:49:", StringComparison.Ordinal)).IsTrue();
	}

	[Test]
	public async Task DedupKeyDiffersForDifferentContentOrClassId()
	{
		string original = AssetDeduplicationRegistry.ComputeKey(49, [1, 2, 3]);
		string differentContent = AssetDeduplicationRegistry.ComputeKey(49, [1, 2, 4]);
		string differentClass = AssetDeduplicationRegistry.ComputeKey(83, [1, 2, 3]);

		await Assert.That(original).IsNotEqualTo(differentContent);
		await Assert.That(original).IsNotEqualTo(differentClass);
	}

	[Test]
	public async Task StaticBatchInfoDefaultIsDetected()
	{
		IStaticBatchInfo info = new StaticBatchInfo();

		await Assert.That(info.IsDefault()).IsTrue();
	}

	[Test]
	public async Task StaticBatchInfoInitializeStoresContiguousRange()
	{
		IStaticBatchInfo info = new StaticBatchInfo();

		info.Initialize([2, 3, 4]);

		await Assert.That(info.FirstSubMesh).IsEqualTo((ushort)2);
		await Assert.That(info.SubMeshCount).IsEqualTo((ushort)3);
		await Assert.That(info.IsDefault()).IsFalse();
	}

	[Test]
	public async Task StaticBatchInfoInitializeRejectsNonContiguousRange()
	{
		IStaticBatchInfo info = new StaticBatchInfo();

		await Assert.That(() => info.Initialize([2, 4])).Throws<Exception>();
	}

	[Test]
	public async Task GameObjectNameCleanerRemovesCloneAndNumericSuffixes()
	{
		await Assert.That(GameObjectNameCleaner.CleanName("BatchCube(Clone)")).IsEqualTo("BatchCube");
		await Assert.That(GameObjectNameCleaner.CleanName("BatchCube(1)")).IsEqualTo("BatchCube");
		await Assert.That(GameObjectNameCleaner.CleanName("  BatchCube(Clone)(2)  ")).IsEqualTo("BatchCube");
	}

	[Test]
	public async Task NewPremiumFeaturesAreDisabledByDefault()
	{
		ProcessingSettings settings = new();

		await Assert.That(settings.EnableStaticMeshSeparation).IsFalse();
		await Assert.That(settings.EnableAssetDeduplication).IsFalse();
	}

	[Test]
	public async Task ShaderDecompileFallbackWritesExplicitWarning()
	{
		StringBuilder stringBuilder = new();
		using StringWriter writer = new(stringBuilder, CultureInfo.InvariantCulture);

		DecompiledShaderTextExporter.WriteWarningHeader(writer);

		string output = stringBuilder.ToString();
		await Assert.That(output.Contains("Shader decompilation failed for this shader", StringComparison.Ordinal)).IsTrue();
		await Assert.That(output.Contains("dummy shader body", StringComparison.Ordinal)).IsTrue();
	}

	[Test]
	public async Task DedupKeySeparatesCategoriesAndDiscriminators()
	{
		byte[] content = [10, 20, 30, 40];

		string audio = AssetDeduplicationRegistry.ComputeKey("AudioClip", 83, content, "default|ogg");
		string video = AssetDeduplicationRegistry.ComputeKey("VideoClip", 329, content, "default|ogg");
		string audioWithDifferentImporter = AssetDeduplicationRegistry.ComputeKey("AudioClip", 83, content, "default|wav");
		string audioAgain = AssetDeduplicationRegistry.ComputeKey("AudioClip", 83, content, "default|ogg");

		await Assert.That(audio).IsNotEqualTo(video);
		await Assert.That(audio).IsNotEqualTo(audioWithDifferentImporter);
		await Assert.That(audio).IsEqualTo(audioAgain);
	}

	[Test]
	public async Task DedupKeyStartsWithCategoryAndClassId()
	{
		string key = AssetDeduplicationRegistry.ComputeKey("MovieTexture", 152, [1, 2, 3]);

		await Assert.That(key.StartsWith("MovieTexture:152:", StringComparison.Ordinal)).IsTrue();
	}

	[Test]
	public async Task DxilIsDetectedFromDxbcContainer()
	{
		byte[] container = CreateDxilContainer();

		await Assert.That(DxilHandler.IsDxil(container)).IsTrue();
		await Assert.That(DxilHandler.IsDxil(new byte[64])).IsFalse();
	}

	[Test]
	public async Task DxilDisassemblyRequiresWindowsDxc()
	{
		if (OperatingSystem.IsWindows())
		{
			return;
		}

		byte[] container = CreateDxilContainer();

		bool supported = DxilHandler.TryDisassemble(container, out string? _, out string? reason);

		await Assert.That(supported).IsFalse();
		await Assert.That(reason).IsNotNull();
		await Assert.That(reason).Contains("Windows-only");
	}

	private static byte[] CreateDxilContainer()
	{
		byte[] container = new byte[64];
		System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(container, 0x43425844); // "DXBC"
		System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(container.AsSpan(28), 1); // 1 chunk
		System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(container.AsSpan(32), 0x4C495844); // "DXIL"
		System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(container.AsSpan(36), 0); // chunk size
		return container;
	}
}
