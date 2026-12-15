using AsmResolver.DotNet;

namespace AssetRipper.Import.Structure.Assembly.Managers;

internal static class ModuleExtensions
{
	public static TypeDefinition? GetType(this ModuleDefinition module, string @namespace, string name)
	{
		IList<TypeDefinition> types = module.TopLevelTypes;

		// Managed reference records use '/' for nested types and may put the full name in the
		// name field with an empty namespace. Normalize both forms before looking anything up.
		string effectiveNamespace = @namespace;
		string effectiveName = name;
		if (string.IsNullOrEmpty(effectiveNamespace))
		{
			int separator = effectiveName.LastIndexOf('.');
			if (separator >= 0)
			{
				effectiveNamespace = effectiveName[..separator];
				effectiveName = effectiveName[(separator + 1)..];
			}
		}

		foreach (TypeDefinition type in types)
		{
			if ((type.Namespace ?? AsmResolver.Utf8String.Empty) == effectiveNamespace && type.Name == effectiveName)
			{
				return type;
			}
		}

		if (effectiveName.Contains('/') || effectiveName.Contains('+'))
		{
			string[] parts = effectiveName.Replace('+', '/').Split('/');
			foreach (TypeDefinition outer in types)
			{
				if ((outer.Namespace ?? AsmResolver.Utf8String.Empty) != effectiveNamespace || outer.Name != parts[0])
				{
					continue;
				}

				TypeDefinition? current = outer;
				for (int i = 1; i < parts.Length; i++)
				{
					current = current.NestedTypes.FirstOrDefault(t => t.Name == parts[i]);
					if (current is null)
					{
						break;
					}
				}
				if (current is not null)
				{
					return current;
				}
			}
		}
		return null;
	}
}
