using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Mono.Cecil;
using FieldAttributes = Mono.Cecil.FieldAttributes;

[assembly:AssemblyVersion(ProjectGenesis.GenesisVersion.Version)]

namespace ProjectGenesis
{
    public static class Preloader
    {
        public static IEnumerable<string> TargetDLLs { get; } = new[] { "Assembly-CSharp.dll", };

        private static TypeDefinition GetTypeByName(this AssemblyDefinition assembly, string name) =>
            assembly.MainModule.Types.FirstOrDefault(t => t.FullName == name);

        private static FieldDefinition GetFieldByName(this TypeDefinition type, string name) =>
            type.Fields.FirstOrDefault(t => t.Name == name);

        private static void AddEnumField(this TypeDefinition type, string name, byte value)
        {
            if (type.GetFieldByName("value__")?.FieldType.MetadataType != MetadataType.Byte)
                throw new InvalidOperationException($"Expected byte enum {type.FullName}");

            FieldDefinition existing = type.Fields.FirstOrDefault(f => f.Name == name || object.Equals(f.Constant, value));
            if (existing != null)
            {
                if (existing.Name == name && existing.IsLiteral && object.Equals(existing.Constant, value)) return;

                throw new InvalidOperationException($"Conflicting enum member {type.FullName}.{name} = {value}");
            }

            const FieldAttributes fieldAttributes =
                FieldAttributes.Static | FieldAttributes.Literal | FieldAttributes.Public | FieldAttributes.HasDefault;

            type.Fields.Add(new FieldDefinition(name, fieldAttributes, type) { Constant = value, });
        }

        private static void AddTypeField(this AssemblyDefinition assembly, string typeName, string oriFieldName, string newFieldName,
            bool notSerialized = false)
        {
            TypeDefinition type = assembly.GetTypeByName(typeName);
            if (type == null) throw new InvalidOperationException($"Type not found: {typeName}");

            FieldDefinition oriField = type.GetFieldByName(oriFieldName);
            if (oriField == null) throw new InvalidOperationException($"Field not found: {type.FullName}.{oriFieldName}");

            FieldAttributes attributes = oriField.Attributes;
            if (notSerialized) attributes |= FieldAttributes.NotSerialized;

            FieldDefinition existing = type.GetFieldByName(newFieldName);
            if (existing != null)
            {
                if (existing.FieldType.FullName != oriField.FieldType.FullName || existing.Attributes != attributes)
                    throw new InvalidOperationException($"Conflicting field {type.FullName}.{newFieldName}");

                return;
            }

            type.Fields.Add(new FieldDefinition(newFieldName, attributes, oriField.FieldType));
        }

        public static void Patch(AssemblyDefinition assembly)
        {
            TypeDefinition veinType = assembly.GetTypeByName("EVeinType");
            if (veinType == null) throw new InvalidOperationException("Type not found: EVeinType");

            FieldDefinition max = veinType.Fields.FirstOrDefault(i => i.Name == "Max" && object.Equals(i.Constant, (byte)15));

            if (max != null) veinType.Fields.Remove(max);

            veinType.AddEnumField("Aluminum", 15);
            veinType.AddEnumField("Radioactive", 16);
            veinType.AddEnumField("Niobium", 17);
            veinType.AddEnumField("Sulfur", 18);
            veinType.AddEnumField("Salt", 19);
            veinType.AddEnumField("Tholin", 20);

            assembly.AddTypeField("PlanetData", "birthResourcePoint0", "birthResourcePoint2");
            assembly.AddTypeField("PlanetData", "birthResourcePoint0", "birthResourcePoint3");
            assembly.AddTypeField("PlanetData", "birthResourcePoint0", "birthResourcePoint4");

            assembly.AddTypeField("GameDesc", "isSandboxMode", "isFastStartMode");

            assembly.AddTypeField("RecipeProto", "TimeSpend", "PowerFactor", true);
            assembly.AddTypeField("RecipeProto", "TimeSpend", "Overflow", true);
        }
    }
}
