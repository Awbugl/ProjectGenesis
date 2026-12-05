using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;

namespace ProjectGenesis.Patches
{
    internal static partial class MegaAssemblerPatches
    {
        private static readonly FieldInfo IsStationField = AccessTools.Field(typeof(PrefabDesc), nameof(PrefabDesc.isStation));
        private static readonly FieldInfo IsAssemblerField = AccessTools.Field(typeof(PrefabDesc), nameof(PrefabDesc.isAssembler));

        [HarmonyPatch(typeof(BuildTool_Path), nameof(BuildTool_Path.CheckBuildConditions))]
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> BuildTool_Path_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var matcher = new CodeMatcher(instructions);

            matcher.MatchForward(false, new CodeMatch(OpCodes.Ldloc_S), new CodeMatch(OpCodes.Ldfld, IsStationField));

            CodeInstruction instruction = matcher.Instruction;

            matcher.Advance(2).InsertAndAdvance(new CodeInstruction(instruction), new CodeInstruction(OpCodes.Ldfld, IsAssemblerField),
                new CodeInstruction(OpCodes.Or));

            return matcher.InstructionEnumeration();
        }


        [HarmonyPatch(typeof(BuildTool_Path), nameof(BuildTool_Path.DeterminePreviews))]
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> BuildTool_Path_DeterminePreviews_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var matcher = new CodeMatcher(instructions);

            // 0.10.35 reindexes the locals of DeterminePreviews, so match any "ldloc*; ldfld isStation" pair
            // instead of one specific local index. After MatchForward, CodeMatcher.Pos is the first
            // matched instruction (the ldloc), so copy it and insert after the ldfld.
            for (var i = 0; i < 2; i++)
            {
                matcher.MatchForward(false, new CodeMatch(ci => IsLocalLoad(ci.opcode)), new CodeMatch(OpCodes.Ldfld, IsStationField));

                if (matcher.IsInvalid) return matcher.InstructionEnumeration();

                CodeInstruction loadPrefab = matcher.Instruction;

                matcher.Advance(2).InsertAndAdvance(new CodeInstruction(loadPrefab), new CodeInstruction(OpCodes.Ldfld, IsAssemblerField),
                    new CodeInstruction(OpCodes.Or));
            }

            return matcher.InstructionEnumeration();
        }

        private static bool IsLocalLoad(OpCode opcode) => opcode == OpCodes.Ldloc || opcode == OpCodes.Ldloc_S ||
            (opcode.Value >= OpCodes.Ldloc_0.Value && opcode.Value <= OpCodes.Ldloc_3.Value);

        [HarmonyPatch(typeof(UISlotPicker), nameof(UISlotPicker.Determine))]
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> UISlotPicker_Determine_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var matcher = new CodeMatcher(instructions);

            matcher.MatchForward(false, new CodeMatch(OpCodes.Ldfld, EntityData_StationId_Field), new CodeMatch(OpCodes.Stloc_S),
                new CodeMatch(OpCodes.Ldloc_S), new CodeMatch(OpCodes.Ldc_I4_0), new CodeMatch(OpCodes.Ble));

            List<CodeInstruction> ins = matcher.InstructionsWithOffsets(-5, -1);

            matcher.Advance(1).InsertAndAdvance(ins).InsertAndAdvance(new CodeInstruction(OpCodes.Ldfld, EntityData_AssemblerId_Field))
               .InsertAndAdvance(new CodeInstruction(OpCodes.Or));

            return matcher.InstructionEnumeration();
        }
    }
}
