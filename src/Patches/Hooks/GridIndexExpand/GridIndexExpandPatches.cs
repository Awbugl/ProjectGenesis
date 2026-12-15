using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace ProjectGenesis.Patches
{
    internal static class GridIndexExpandPatches
    {
        [HarmonyPatch(typeof(UIGame), nameof(UIGame._OnInit))]
        [HarmonyPostfix]
        public static void UIGame_OnInit_Postfix(UIGame __instance) =>
            __instance.assemblerWindow.recipeGroup.sizeDelta = new Vector2(190, 100);

        [HarmonyPatch(typeof(UIStationStorage), nameof(UIStationStorage.OnSelectItemButtonClick))]
        [HarmonyTranspiler]
        [HarmonyPriority(Priority.Last)]
        public static IEnumerable<CodeInstruction> UIStationStorage_OnSelectItemButtonClick_Transpiler(
            IEnumerable<CodeInstruction> instructions)
        {
            var matcher = new CodeMatcher(instructions);
            matcher.MatchForward(false, new CodeMatch(OpCodes.Ldc_R4, -300f));
            matcher.SetOperandAndAdvance(-600f);

            return matcher.InstructionEnumeration();
        }
    }
}
