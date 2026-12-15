using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;

namespace ProjectGenesis.Patches
{
    public static class GammaGeneratorPatches
    {
        [HarmonyPatch(typeof(PowerGeneratorComponent), nameof(PowerGeneratorComponent.GameTick_Gamma))]
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> PowerGeneratorComponent_GameTick_Gamma_Transpiler(
            IEnumerable<CodeInstruction> instructions)
        {
            var matcher = new CodeMatcher(instructions);

            // 剩余点数和新装入催化剂的首个消耗周期都按十倍扣减。增产等级由原版在装入时结算。
            var points = AccessTools.Field(typeof(PowerGeneratorComponent), nameof(PowerGeneratorComponent.catalystPoint));
            matcher.MatchForward(false, new CodeMatch(OpCodes.Ldfld, points), new CodeMatch(OpCodes.Ldc_I4_1),
                new CodeMatch(OpCodes.Sub), new CodeMatch(OpCodes.Stfld, points));
            matcher.Repeat(match => match.Advance(1).SetAndAdvance(OpCodes.Ldc_I4_S, (sbyte)10));
            return matcher.InstructionEnumeration();
        }

        [HarmonyPatch(typeof(UIPowerGeneratorWindow), nameof(UIPowerGeneratorWindow._OnUpdate))]
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> UIPowerGeneratorWindow_OnUpdate_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (CodeInstruction instruction in instructions)
            {
                if (instruction.opcode == OpCodes.Ldstr && (string)instruction.operand == "0.100 / min") instruction.operand = "1 / min";
                yield return instruction;
            }
        }
    }
}
