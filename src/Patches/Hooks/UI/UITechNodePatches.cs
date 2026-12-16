using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

// ReSharper disable InconsistentNaming

namespace ProjectGenesis.Patches
{
    internal static class UITechNodePatches
    {
        [HarmonyPatch(typeof(UITechNode), nameof(UITechNode.DoBuyoutTech))]
        [HarmonyPatch(typeof(UITechNode), nameof(UITechNode.DoStartTech))]
        [HarmonyPatch(typeof(UITechNode), nameof(UITechNode.OnPointerEnter))]
        [HarmonyPatch(typeof(UITechNode), nameof(UITechNode.OnPointerExit))]
        [HarmonyPatch(typeof(UITechNode), nameof(UITechNode.OnPointerDown))]
        [HarmonyPatch(typeof(UITechNode), nameof(UITechNode.OnOtherIconClick))]
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> UITechNode_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var matcher = new CodeMatcher(instructions);
            matcher.MatchForward(true, new CodeMatch(OpCodes.Ldarg_0),
                new CodeMatch(OpCodes.Ldfld, AccessTools.Field(typeof(UITechNode), nameof(UITechNode.techProto))),
                new CodeMatch(OpCodes.Ldfld, AccessTools.Field(typeof(Proto), nameof(Proto.ID))), new CodeMatch(OpCodes.Ldc_I4_1));

            matcher.SetInstructionAndAdvance(Transpilers.EmitDelegate<Func<int, bool>>(id => InitialTechPatches.InitialTechs.Contains(id)));
            matcher.SetOpcodeAndAdvance(OpCodes.Brfalse_S);

            return matcher.InstructionEnumeration();
        }

        internal static void RefreshNode(UITechNode node)
        {
            TechProto tech = node.techProto;
            if (tech == null || tech.ID > 1999 || tech.IsHiddenTech || node.tree?.page != 0 || !ProjectGenesis.HideTechModeEntry.Value)
                return;

            GameHistoryData history = GameMain.history;
            bool unlocked = history.TechUnlocked(tech.ID);
            int[] prerequisites = tech.PreTechs.Length > 0 ? tech.PreTechs : tech.PreTechsImplicit;
            bool visible = unlocked || prerequisites.Length == 0;
            for (int i = 0; !visible && i < prerequisites.Length; i++)
                visible = history.TechUnlocked(prerequisites[i]);

            if (node.gameObject.activeSelf != visible) node.gameObject.SetActive(visible);
            if (tech.postTechArray.Length > 0 && node.connGroup.gameObject.activeSelf != unlocked)
                node.connGroup.gameObject.SetActive(unlocked);
        }

        // 原版初始化会直接按升级等级索引元数据表，独立于 HasPrerequisite 的判定。
        [HarmonyPatch(typeof(UITechNode), nameof(UITechNode.SetTechPrerequisite))]
        [HarmonyPrefix]
        public static bool UITechNode_Prerequisite_Prefix() => false;

        [HarmonyPatch(typeof(UITechNode), nameof(UITechNode.UpdateLayoutDynamic))]
        [HarmonyPostfix]
        public static void UITechNode_UpdateLayoutDynamic(UITechNode __instance, bool forceUpdate = false, bool forceReset = false)
        {
            float num4 = Mathf.Clamp(
                Mathf.Max(__instance.unlockText.preferredWidth - 40f + __instance.unlockTextTrans.anchoredPosition.x,
                    Math.Min(__instance.techProto.unlockRecipeArray.Length, 3) * 46) + __instance.baseWidth, __instance.minWidth,
                __instance.maxWidth);

            float x = __instance.focusState < 1f
                ? Mathf.Lerp(__instance.minWidth, num4, __instance.focusState)
                : Mathf.Lerp(num4, __instance.maxWidth, __instance.focusState - 1f);

            __instance.panelRect.sizeDelta = new Vector2(x, __instance.panelRect.sizeDelta.y);

            __instance.titleText.rectTransform.sizeDelta =
                new Vector2(x - (GameMain.history.TechState(__instance.techProto.ID).curLevel > 0 ? 65 : 25), 24f);
        }
    }
}
