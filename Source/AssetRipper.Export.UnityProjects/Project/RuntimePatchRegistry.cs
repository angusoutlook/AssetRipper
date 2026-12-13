namespace AssetRipper.Export.UnityProjects.Project;

public sealed record RuntimePatch(
	string Id,
	string Target,
	string Source,
	string Reason,
	string Replay,
	string Undo,
	bool LostOnReexport);

/// <summary>
/// Known runtime compatibility workarounds that are not safe to generalize in
/// the exporter. Entries provide reproducible replay/undo instructions and
/// explicitly state whether a re-export loses the fix.
/// </summary>
public static class RuntimePatchRegistry
{
	public static IReadOnlyList<RuntimePatch> Patches { get; } =
	[
		new RuntimePatch(
			"MirrorWeaverCS0507",
			"Assets/Scripts/**/*.cs",
			"docs/knowledge/mirror-weaver-cs0507.md",
			"Mirror Weaver injects public virtual SyncVars methods into Player IL; ILSpy emits public override, which conflicts with Mirror's protected base methods.",
			"Replace `public override void SerializeSyncVars/DeserializeSyncVars` with `protected override` in exported scripts.",
			"Restore the original decompiled script files or re-export.",
			true),
		new RuntimePatch(
			"ReadOnlyStructCS0191",
			"Assets/Scripts/**/*.cs",
			"docs/knowledge/readonly-struct-object-initializer-cs0191.md",
			"ILSpy emits an object initializer for IL that writes readonly struct fields after construction.",
			"Replace `new <ReadOnlyStruct> { ... }` with a constructor call whose parameter order matches the field assignments.",
			"Restore the original generated script or re-export.",
			true),
		new RuntimePatch(
			"UniTaskParticleCallback",
			"UniTask.dll",
			"docs/knowledge/unitask-onparticleupdatejobscheduled.md",
			"Unity expects a parameterless OnParticleUpdateJobScheduled message, but UniTask has a method with ParticleSystemJobData.",
			"Rename the parameterized method and add a parameterless IL entry point that calls it.",
			"Restore the original DLL from AuxiliaryFiles/GameAssemblies.",
			true),
		new RuntimePatch(
			"SteamRestartAppIfNecessary",
			"Heathen.Steamworks.dll / Assets/Scripts/Assembly-CSharp/SteamManager.cs",
			"docs/knowledge/steam-relaunch-dialog-in-editor.md",
			"Steam interprets RestartAppIfNecessary in Editor as a request to relaunch the game.",
			"Patch the IL call to return false and guard the decompiled C# call with `#if !UNITY_EDITOR`.",
			"Restore the original DLL and script or re-export.",
			true),
		new RuntimePatch(
			"FmodPlatformSettings",
			"FMODUnity.dll / FMODStudioSettings.asset",
			"docs/knowledge/fmod-settings-platform-bank-path.md",
			"AssetRipper splits FMOD settings and platform sub-assets, breaking Resources.Load and Platform list population.",
			"Restore the main settings file name and patch PopulatePlatformsFromAsset to return without clearing deserialized platforms.",
			"Restore the original DLL and asset file names or re-export.",
			true),
		new RuntimePatch(
			"NativePluginsAndStreamingAssets",
			"Assets/Plugins / Assets/StreamingAssets",
			"docs/knowledge/native-plugins-and-streaming-assets.md",
			"AssetRipper does not copy native plugins; StreamingAssets are copied only when settings and platform paths allow it.",
			"Copy required native bundles/dylibs from the original game; check StreamingAssetsMode and platform path before copying StreamingAssets manually.",
			"Delete the copied files if a clean export is required.",
			true),
	];

	public static RuntimePatch? Find(string id) => Patches.FirstOrDefault(patch => patch.Id.Equals(id, StringComparison.Ordinal));
}
