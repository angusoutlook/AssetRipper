using AssetRipper.SourceGenerated.Extensions.Enums.Shader.SerializedShader;
using System.Globalization;
using System.Text;

namespace AssetRipper.Export.UnityProjects.Shaders;

/// <summary>
/// Emits compilable HLSL templates that restore the property semantics found
/// in the verified baseline. Templates only reference properties that exist in the serialized
/// shader, so a profile mismatch degrades safely instead of producing shader
/// compile errors.
/// </summary>
public sealed class SemanticShaderTemplates
{
	private readonly UnityVersionProfile profile;

	public SemanticShaderTemplates(UnityVersionProfile profile)
	{
		this.profile = profile ?? throw new ArgumentNullException(nameof(profile));
	}

	public void Write(TextWriter writer, int indent, ShaderCompatibilityInput input)
	{
		ArgumentNullException.ThrowIfNull(writer);
		ArgumentNullException.ThrowIfNull(input);

		Resolver resolver = new(input.Properties);
		StringBuilder bodyBuilder = new();
		using (StringWriter bodyWriter = new(bodyBuilder, CultureInfo.InvariantCulture))
		{
			bodyWriter.NewLine = "\n";
			WriteBody(bodyWriter, input, resolver);
		}

		WriteLine(writer, indent, $"// Semantic template: {input.Kind} ({profile.Version})");
		WriteLine(writer, indent, "CGPROGRAM");
		WriteLine(writer, indent + 1, "#pragma vertex vert");
		WriteLine(writer, indent + 1, "#pragma fragment frag");
		WriteLine(writer, indent + 1, "#pragma multi_compile_local _ BLIT_DECODE_HDR");
		if (input.Kind is ShaderSemanticKind.UGUI or ShaderSemanticKind.ShaderGraphSpriteUnlit)
		{
			WriteLine(writer, indent + 1, "#pragma multi_compile_local _ UNITY_UI_CLIP_RECT");
			WriteLine(writer, indent + 1, "#pragma multi_compile_local _ UNITY_UI_ALPHACLIP");
		}
		WriteLine(writer, indent + 1, "#include \"UnityCG.cginc\"");
		WriteLine(writer, indent + 1, "struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };");
		WriteLine(writer, indent + 1, "struct v2f { float4 pos : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; float4 worldPosition : TEXCOORD1; };");
		WriteLine(writer, indent + 1, "v2f vert(appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.color = v.color; o.uv = v.uv; o.worldPosition = mul(unity_ObjectToWorld, v.vertex); return o; }");

		foreach (string declaration in resolver.Declarations)
		{
			WriteLine(writer, indent + 1, declaration);
		}
		foreach (string line in bodyBuilder.ToString().Split('\n'))
		{
			WriteLine(writer, indent + 1, line.TrimEnd('\r'));
		}

		WriteLine(writer, indent, "ENDCG");
	}

	private static void WriteBody(TextWriter writer, ShaderCompatibilityInput input, Resolver resolver)
	{
		switch (input.Kind)
		{
			case ShaderSemanticKind.TMPBitmap:
				WriteTmpBitmap(writer, resolver);
				break;
			case ShaderSemanticKind.TMPSdf:
				WriteTmpSdf(writer, resolver);
				break;
			case ShaderSemanticKind.UGUI:
				WriteUi(writer, resolver);
				break;
			case ShaderSemanticKind.PropertyDrivenFog:
				WriteFog(writer, resolver);
				break;
			case ShaderSemanticKind.WaterReflection:
				WriteWater(writer, resolver);
				break;
			case ShaderSemanticKind.FullscreenDistortion:
				WriteFullscreen(writer, resolver);
				break;
			case ShaderSemanticKind.ShaderGraphSpriteUnlit:
			case ShaderSemanticKind.Textured:
			case ShaderSemanticKind.Unknown:
			default:
				WriteTextured(writer, resolver);
				break;
		}
	}

	private static void WriteTextured(TextWriter writer, Resolver resolver)
	{
		string? texture = resolver.Texture("_MainTex", "_BaseMap", "_FaceTex", "_Texture2D")
			?? resolver.SourceTexture()
			?? resolver.AnyTexture();
		string color = resolver.Color("fixed4(0.85, 0.85, 0.85, 1)", "_Color", "_BaseColor", "_TintColor");

		writer.WriteLine("fixed4 frag(v2f i) : SV_Target {");
		writer.WriteLine($"\tfixed4 color = {color};");
		if (texture is null)
		{
			writer.WriteLine("\treturn color * i.color;");
		}
		else
		{
			writer.WriteLine($"\tfixed4 sampled = tex2D({texture}, TRANSFORM_TEX(i.uv, {texture}));");
			writer.WriteLine("\treturn sampled * color * i.color;");
		}
		writer.WriteLine("}");
	}

	private static void WriteUi(TextWriter writer, Resolver resolver)
	{
		string? texture = resolver.Texture("_MainTex", "_FaceTex");
		string color = resolver.Color("fixed4(0.9, 0.9, 0.9, 1)", "_Color");
		string clipRect = resolver.Color("float4(0, 0, 0, 0)", "_ClipRect");

		writer.WriteLine("fixed4 frag(v2f i) : SV_Target {");
		writer.WriteLine($"\tfixed4 color = {color};");
		writer.WriteLine("\tfixed4 sampled = fixed4(0.9, 0.9, 0.9, 1);");
		if (texture is not null)
		{
			writer.WriteLine($"\tsampled = tex2D({texture}, TRANSFORM_TEX(i.uv, {texture}));");
		}
		writer.WriteLine("\tfixed4 result = sampled * color * i.color;");
		writer.WriteLine($"\tfloat4 rect = {clipRect};");
		writer.WriteLine("\t#ifdef UNITY_UI_CLIP_RECT");
		writer.WriteLine("\tif (rect.z > rect.x || rect.w > rect.y) {");
		writer.WriteLine("\t\tfloat2 delta = i.worldPosition.xy - rect.xy;");
		writer.WriteLine("\t\tfloat2 inside = step(0, delta) * step(delta, rect.zw - rect.xy);");
		writer.WriteLine("\t\tclip(inside.x * inside.y - 0.001);");
		writer.WriteLine("\t}");
		writer.WriteLine("\t#endif");
		writer.WriteLine("\t#ifdef UNITY_UI_ALPHACLIP");
		writer.WriteLine("\tclip(result.a - 0.001);");
		writer.WriteLine("\t#endif");
		writer.WriteLine("\treturn result;");
		writer.WriteLine("}");
	}

	private static void WriteTmpBitmap(TextWriter writer, Resolver resolver)
	{
		string? atlas = resolver.Texture("_MainTex", "_FaceTex");
		string color = resolver.Color("fixed4(0.9, 0.9, 0.9, 1)", "_Color");
		string outline = resolver.Color("fixed4(0, 0, 0, 0)", "_OutLine", "_OutlineColor");
		string shadow = resolver.Color("fixed4(0, 0, 0, 0)", "_Shadow", "_ShadowColor");
		string clipRect = resolver.Color("float4(-32767, -32767, 32767, 32767)", "_ClipRect");

		writer.WriteLine("fixed4 frag(v2f i) : SV_Target {");
		writer.WriteLine($"\tfixed4 color = {color};");
		writer.WriteLine($"\tfixed4 outlineColor = {outline};");
		writer.WriteLine($"\tfixed4 shadowColor = {shadow};");
		writer.WriteLine("\tfixed4 atlas = fixed4(0, 0, 0, 0);");
		if (atlas is not null)
		{
			writer.WriteLine($"\tatlas = tex2D({atlas}, TRANSFORM_TEX(i.uv, {atlas}));");
		}
		writer.WriteLine("\tfixed4 result = fixed4(atlas.r * color.rgb, atlas.r * atlas.a * color.a);");
		writer.WriteLine("\tresult += fixed4(atlas.g * outlineColor.rgb, atlas.a * atlas.g) * outlineColor.a;");
		writer.WriteLine("\tresult += fixed4(atlas.b * shadowColor.rgb, atlas.a * atlas.b) * shadowColor.a;");
		writer.WriteLine("\tresult *= i.color;");
		writer.WriteLine($"\tfloat4 rect = {clipRect};");
		writer.WriteLine("\t#ifdef UNITY_UI_CLIP_RECT");
		writer.WriteLine("\tif (rect.z > rect.x || rect.w > rect.y) {");
		writer.WriteLine("\t\tfloat2 delta = i.worldPosition.xy - rect.xy;");
		writer.WriteLine("\t\tfloat2 inside = step(0, delta) * step(delta, rect.zw - rect.xy);");
		writer.WriteLine("\t\tresult *= inside.x * inside.y;");
		writer.WriteLine("\t}");
		writer.WriteLine("\t#endif");
		writer.WriteLine("\t#ifdef UNITY_UI_ALPHACLIP");
		writer.WriteLine("\tclip(result.a - 0.001);");
		writer.WriteLine("\t#endif");
		writer.WriteLine("\treturn result;");
		writer.WriteLine("}");
	}

	private static void WriteTmpSdf(TextWriter writer, Resolver resolver)
	{
		string? atlas = resolver.Texture("_MainTex", "_FaceTex");
		string faceColor = resolver.Color("fixed4(0.9, 0.9, 0.9, 1)", "_FaceColor", "_Color");

		writer.WriteLine("fixed4 frag(v2f i) : SV_Target {");
		writer.WriteLine($"\tfixed4 faceColor = {faceColor};");
		writer.WriteLine("\tfixed4 atlas = fixed4(0.9, 0.9, 0.9, 1);");
		if (atlas is not null)
		{
			writer.WriteLine($"\tatlas = tex2D({atlas}, TRANSFORM_TEX(i.uv, {atlas}));");
		}
		writer.WriteLine("\treturn fixed4(faceColor.rgb * i.color.rgb, faceColor.a * atlas.a * i.color.a);");
		writer.WriteLine("}");
	}

	private static void WriteFog(TextWriter writer, Resolver resolver)
	{
		string alpha = resolver.Float("1", "_Alpha");
		string speed = resolver.Float("0.05", "_FogSpeed");
		string size = resolver.Float("1", "_FogSize");
		string camera = resolver.Color("float4(0, 0, 0, 0)", "_CameraPos");
		string color = resolver.Color("fixed4(0.9, 0.9, 0.9, 1)", "_Color");

		writer.WriteLine("fixed4 frag(v2f i) : SV_Target {");
		writer.WriteLine($"\tfixed4 color = {color};");
		writer.WriteLine($"\tfloat2 p = i.worldPosition.xz / max({size}, 0.001) + {camera}.xz * 0.01;");
		writer.WriteLine($"\tfloat wave = sin(p.x * 6.0 + _Time.y * {speed}) * 0.5 + 0.5;");
		writer.WriteLine($"\tfloat a = saturate({alpha} * wave * i.color.a);");
		writer.WriteLine("\treturn fixed4(color.rgb * i.color.rgb, a);");
		writer.WriteLine("}");
	}

	private static void WriteWater(TextWriter writer, Resolver resolver)
	{
		string? reflection = resolver.Texture("_Texture2D", "_MainTex");
		string? waterMap = resolver.Texture("_WaterTexture", "_NoiseTexture");
		string waterColor = resolver.Color("fixed4(1, 1, 1, 0.25)", "_WaterColor", "_Color");

		writer.WriteLine("fixed4 frag(v2f i) : SV_Target {");
		writer.WriteLine($"\tfixed4 waterColor = {waterColor};");
		writer.WriteLine("\tfloat2 offset = 0;");
		if (waterMap is not null)
		{
			writer.WriteLine($"\toffset = (tex2D({waterMap}, i.uv * 2.0 + _Time.y * 0.02).rg - 0.5) * 0.06;");
		}
		writer.WriteLine("\tfixed4 reflected = fixed4(0.9, 0.9, 0.9, 1);");
		if (reflection is not null)
		{
			writer.WriteLine($"\treflected = tex2D({reflection}, saturate(i.uv + offset));");
		}
		writer.WriteLine("\treturn fixed4(reflected.rgb * waterColor.rgb * i.color.rgb, waterColor.a * i.color.a);");
		writer.WriteLine("}");
	}

	private static void WriteFullscreen(TextWriter writer, Resolver resolver)
	{
		string? source = resolver.Texture("_MainTex", "_Texture2D", "_BaseMap", "_ScreenTexture", "_BlitTexture", "_SourceTex")
			?? resolver.SourceTexture()
			?? resolver.AnyTexture();
		string? noise = resolver.Texture("_NoiseTexture", "_DistTex", "_MaskTex", "_GlitchTex", "_WaterTexture", "_FlowTex", source)
			?? resolver.DisturbanceTexture(source);
		string color = resolver.Color("fixed4(0.9, 0.9, 0.9, 1)", "_Color");

		writer.WriteLine("fixed4 frag(v2f i) : SV_Target {");
		writer.WriteLine($"\tfixed4 color = {color};");
		writer.WriteLine("\tfloat2 offset = 0;");
		if (noise is not null)
		{
			writer.WriteLine($"\toffset = (tex2D({noise}, i.uv + _Time.y * 0.01).rg - 0.5) * 0.05;");
		}
		writer.WriteLine("\tfixed4 sampled = fixed4(0.9, 0.9, 0.9, 1);");
		if (source is not null)
		{
			writer.WriteLine($"\tsampled = tex2D({source}, saturate(i.uv + offset));");
		}
		writer.WriteLine("\treturn fixed4(sampled.rgb * color.rgb * i.color.rgb, sampled.a * color.a * i.color.a);");
		writer.WriteLine("}");
	}

	private static void WriteLine(TextWriter writer, int indent, string text)
	{
		for (int i = 0; i < indent; i++)
		{
			writer.Write('\t');
		}
		writer.WriteLine(text);
	}

	private sealed class Resolver
	{
		private readonly IReadOnlyDictionary<string, SerializedPropertyType> properties;
		private readonly List<string> declarationList = new();
		private readonly HashSet<string> declared = new(StringComparer.Ordinal);

		public Resolver(IReadOnlyDictionary<string, SerializedPropertyType> properties)
		{
			this.properties = properties;
		}

		public IEnumerable<string> Declarations => declarationList;

		public string Color(string fallback, params string[] names)
		{
			foreach (string name in names)
			{
				if (!properties.TryGetValue(name, out SerializedPropertyType type))
				{
					continue;
				}
				switch (type)
				{
					case SerializedPropertyType.Color:
					case SerializedPropertyType.Vector:
						Declare($"float4 {name};", name);
						return name;
					case SerializedPropertyType.Float:
					case SerializedPropertyType.Range:
					case SerializedPropertyType.Int:
						Declare($"float {name};", name);
						return $"float4({name}, {name}, {name}, 1)";
				}
			}
			return fallback;
		}

		public string Float(string fallback, params string[] names)
		{
			foreach (string name in names)
			{
				if (!properties.TryGetValue(name, out SerializedPropertyType type))
				{
					continue;
				}
				switch (type)
				{
					case SerializedPropertyType.Color:
					case SerializedPropertyType.Vector:
						Declare($"float4 {name};", name);
						return $"{name}.x";
					case SerializedPropertyType.Float:
					case SerializedPropertyType.Range:
					case SerializedPropertyType.Int:
						Declare($"float {name};", name);
						return name;
				}
			}
			return fallback;
		}

		public string? Texture(params string?[] names)
		{
			foreach (string name in names)
			{
				if (name is not null && TryDeclareTexture(name))
				{
					return name;
				}
			}
			return null;
		}

		public string? SourceTexture()
		{
			string? texture = FindTexture(name =>
				Contains(name, "main", "base", "screen", "source", "color", "blit", "result", "output", "dist", "glitch", "warp"));
			return texture is null ? null : DeclareTexture(texture);
		}

		public string? DisturbanceTexture(string? excluded)
		{
			string? texture = FindTexture(name =>
				!string.Equals(name, excluded, StringComparison.OrdinalIgnoreCase)
				&& Contains(name, "noise", "dist", "mask", "glitch", "water", "flow", "offset", "warp"));
			return texture is null ? null : DeclareTexture(texture);
		}

		public string? AnyTexture()
		{
			foreach ((string name, SerializedPropertyType type) in properties)
			{
				if (type == SerializedPropertyType.Texture)
				{
					return DeclareTexture(name);
				}
			}
			return null;
		}

		private string? FindTexture(Func<string, bool> predicate)
		{
			foreach ((string name, SerializedPropertyType type) in properties)
			{
				if (type == SerializedPropertyType.Texture && predicate(name))
				{
					return name;
				}
			}
			return null;
		}

		private bool TryDeclareTexture(string name)
		{
			return properties.TryGetValue(name, out SerializedPropertyType type)
				&& type == SerializedPropertyType.Texture
				&& DeclareTexture(name) is not null;
		}

		private string? DeclareTexture(string name)
		{
			Declare($"sampler2D {name};", name);
			Declare($"float4 {name}_ST;", name + "_ST");
			return name;
		}

		private static bool Contains(string value, params string[] candidates)
		{
			foreach (string candidate in candidates)
			{
				if (value.Contains(candidate, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		private void Declare(string declaration, string key)
		{
			if (declared.Add(key))
			{
				declarationList.Add(declaration);
			}
		}
	}
}
