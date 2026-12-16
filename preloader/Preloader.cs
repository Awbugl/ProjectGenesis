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

        internal static void AddTypeField(this AssemblyDefinition assembly, string typeName, string oriFieldName, string newFieldName,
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
            assembly.AddTypeField("GameDesc", "isSandboxMode", "isFastStartMode");

            assembly.AddTypeField("RecipeProto", "TimeSpend", "PowerFactor", true);
            assembly.AddTypeField("RecipeProto", "TimeSpend", "Overflow", true);
        }
    }
}
