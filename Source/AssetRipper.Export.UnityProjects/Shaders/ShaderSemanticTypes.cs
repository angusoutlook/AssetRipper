using AssetRipper.Primitives;
using AssetRipper.SourceGenerated.Extensions.Enums.Shader.SerializedShader;

namespace AssetRipper.Export.UnityProjects.Shaders;

public enum ShaderSemanticKind
{
	Unknown,
	Textured,
	UGUI,
	TMPBitmap,
	TMPSdf,
	ShaderGraphSpriteUnlit,
	FullscreenDistortion,
	PropertyDrivenFog,
	WaterReflection,
}

[Flags]
public enum MaterialShaderUsage
{
	None = 0,
	TextMeshPro = 1 << 0,
	UGUI = 1 << 1,
	PropertyBlockDriven = 1 << 2,
	Fullscreen = 1 << 3,
}

public sealed class ShaderCompatibilityInput
{
	public ShaderCompatibilityInput(
		string name,
		ShaderSemanticKind kind,
		UnityVersionProfile profile,
		IReadOnlyDictionary<string, SerializedPropertyType> properties,
		IReadOnlyDictionary<string, string> tags,
		MaterialShaderUsage usage)
	{
		Name = name ?? throw new ArgumentNullException(nameof(name));
		Kind = kind;
		Profile = profile ?? throw new ArgumentNullException(nameof(profile));
		Properties = properties ?? throw new ArgumentNullException(nameof(properties));
		Tags = tags ?? throw new ArgumentNullException(nameof(tags));
		Usage = usage;
	}

	public string Name { get; }
	public ShaderSemanticKind Kind { get; }
	public UnityVersionProfile Profile { get; }
	public IReadOnlyDictionary<string, SerializedPropertyType> Properties { get; }
	public IReadOnlyDictionary<string, string> Tags { get; }
	public MaterialShaderUsage Usage { get; }

	public bool HasProperty(string name) => Properties.ContainsKey(name);

	public bool HasTag(string key) => Tags.ContainsKey(key);

	public string? GetTag(string key) => Tags.TryGetValue(key, out string? value) ? value : null;
}
