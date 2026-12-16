using AsmResolver.DotNet;
using AsmResolver.PE.DotNet.Metadata.Tables;
using AssetRipper.Import.Structure.Assembly;
using AssetRipper.Import.Structure.Assembly.Managers;

namespace AssetRipper.Tests;

internal class ForwardedTypeLookupTests
{
	private const string FacadeAssemblyName = "UnityEngine";
	private const string ImplementationAssemblyName = "UnityEngine.TilemapModule";
	private const string TypeNamespace = "UnityEngine.Tilemaps";
	private const string TypeName = "Tile";

	[Test]
	public async Task ForwardedTypeIsResolvedFromTargetAssembly()
	{
		using MonoManager manager = CreateManager();

		ScriptIdentifier scriptID = manager.GetScriptID(FacadeAssemblyName, TypeNamespace, TypeName);

		await Assert.That(scriptID.IsDefault).IsFalse();
		await Assert.That(manager.IsValid(scriptID)).IsTrue();
		TypeDefinition resolved = manager.GetTypeDefinition(scriptID);
		await Assert.That(resolved.Namespace?.ToString()).IsEqualTo(TypeNamespace);
		await Assert.That(resolved.Name?.ToString()).IsEqualTo(TypeName);
		await Assert.That(manager.IsAssemblyLoaded(ImplementationAssemblyName)).IsTrue();
	}

	[Test]
	public async Task MissingForwardedTypeDoesNotResolve()
	{
		using MonoManager manager = CreateManager();

		ScriptIdentifier scriptID = manager.GetScriptID(FacadeAssemblyName, TypeNamespace, "MissingTile");

		await Assert.That(scriptID.IsDefault).IsTrue();
	}

	private static MonoManager CreateManager()
	{
		MonoManager manager = new(_ => { });

		AssemblyDefinition implementation = new(ImplementationAssemblyName, new Version(1, 0, 0, 0));
		ModuleDefinition implementationModule = new(ImplementationAssemblyName + ".dll");
		implementation.Modules.Add(implementationModule);
		implementationModule.TopLevelTypes.Add(new TypeDefinition(TypeNamespace, TypeName, TypeAttributes.Public | TypeAttributes.Class));
		manager.Add(implementation);

		AssemblyDefinition facade = new(FacadeAssemblyName, new Version(1, 0, 0, 0));
		ModuleDefinition facadeModule = new(FacadeAssemblyName + ".dll");
		facade.Modules.Add(facadeModule);
		AssemblyReference reference = new(implementation);
		facadeModule.AssemblyReferences.Add(reference);
		facadeModule.ExportedTypes.Add(new ExportedType(reference, TypeNamespace, TypeName));
		manager.Add(facade);

		return manager;
	}
}
