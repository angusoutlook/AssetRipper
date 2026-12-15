using AssetRipper.Import.Platforms;
using AssetRipper.Import.Structure.Assembly;
using AssetRipper.Import.Structure.Platforms;
using AssetRipper.IO.Files;

namespace AssetRipper.Tests;

public class MacGameStructureTests
{
	private const string AppPath = "/game/Test.app";

	private static VirtualFileSystem CreateFileSystem()
	{
		VirtualFileSystem fs = new();
		string dataPath = fs.Path.Join(AppPath, "Contents", "Resources", "Data");
		fs.Directory.Create(dataPath);
		fs.Directory.Create(fs.Path.Join(AppPath, "Contents", "Frameworks"));
		fs.File.WriteAllBytes(fs.Path.Join(AppPath, "Contents", "Frameworks", "GameAssembly.dylib"), [0]);
		string metadataPath = fs.Path.Join(dataPath, "il2cpp_data", "Metadata", "global-metadata.dat");
		fs.Directory.Create(fs.Path.GetDirectoryName(metadataPath)!);
		fs.File.WriteAllBytes(metadataPath, [0]);
		return fs;
	}

	private static PlatformGameStructure? Detect(VirtualFileSystem fs, string inputPath)
	{
		List<string> paths = [inputPath];
		PlatformChecker.CheckPlatform(paths, fs, out PlatformGameStructure? platform, out _);
		return platform;
	}

	[Test]
	public async Task AppBundleWithoutTrailingSeparatorIsDetectedAsMacIl2Cpp()
	{
		VirtualFileSystem fs = CreateFileSystem();
		PlatformGameStructure? platform = Detect(fs, AppPath);

		await Assert.That(platform).IsNotNull();
		await Assert.That(platform!.GetType().Name).IsEqualTo("MacGameStructure");
		await Assert.That(platform.Backend).IsEqualTo(ScriptingBackend.IL2Cpp);
		await Assert.That(platform.Name).IsEqualTo("Test");
	}

	[Test]
	public async Task AppBundleWithTrailingSeparatorIsDetectedAsMacIl2Cpp()
	{
		VirtualFileSystem fs = CreateFileSystem();
		PlatformGameStructure? platform = Detect(fs, AppPath + '/');

		await Assert.That(platform).IsNotNull();
		await Assert.That(platform!.GetType().Name).IsEqualTo("MacGameStructure");
		await Assert.That(platform.Backend).IsEqualTo(ScriptingBackend.IL2Cpp);
		await Assert.That(platform.Name).IsEqualTo("Test");
	}
}
