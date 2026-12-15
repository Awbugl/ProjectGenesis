using System.Collections.Generic;
using System.Reflection.Emit;
using DSPCore;
using HarmonyLib;
using ProjectGenesis.Utils;

// ReSharper disable InconsistentNaming

namespace ProjectGenesis.Patches
{
    internal static partial class MegaAssemblerPatches
    {
        private const int SlotBlockLength = 2048;
        private const int SlotOffset = 192;
        private const int SlotStride = 4;

        internal static void RegisterBlueprints() => Blueprints.Register(ProjectGenesis.MODGUID + ".slots", ProjectGenesis.MODGUID,
            CopySlots, ApplySlots, applyPrebuild: ApplySlots);

        private static bool IsMegaAssembler(PlanetFactory factory, int entityId)
        {
            if (entityId <= 0 || entityId >= factory.entityPool.Length || factory.entityPool[entityId].id != entityId) return false;
            int id = factory.entityPool[entityId].assemblerId;
            if (id <= 0 || id >= factory.factorySystem.assemblerPool.Length) return false;
            ref AssemblerComponent assembler = ref factory.factorySystem.assemblerPool[id];
            return assembler.id == id && assembler.speed >= MegaAssemblerSpeed;
        }

        private static int[] CopySlots(PlanetFactory factory, int entityId)
        {
            if (!IsMegaAssembler(factory, entityId)) return null;
            var data = new int[SlotBlockLength];
            SlotData[] slots = GetSlots(factory.planetId, entityId);
            for (int i = 0; i < slots.Length; i++)
            {
                data[SlotOffset + i * SlotStride] = (int)slots[i].dir;
                data[SlotOffset + i * SlotStride + 1] = slots[i].storageIdx;
            }
            return data;
        }

        private static void ApplySlots(PlanetFactory factory, int entityId, int[] data)
        {
            if (data?.Length != SlotBlockLength || !IsMegaAssembler(factory, entityId)) return;
            SlotData[] slots = GetSlots(factory.planetId, entityId);
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i].dir = (IODir)data[SlotOffset + i * SlotStride];
                slots[i].storageIdx = data[SlotOffset + i * SlotStride + 1];
            }
            MultiplayerPackets.SyncSlotsData(factory.planetId, entityId, slots);
        }

        // 旧蓝图把槽位直接写进 2048 个整数，原版只保留第一个加速模式参数。
        [HarmonyPatch(typeof(BuildingParameters), nameof(BuildingParameters.FromParamsArray))]
        [HarmonyPostfix, HarmonyBefore(DSPCorePlugin.PluginGuid)]
        private static void ReadLegacySlots(ref BuildingParameters __instance, int[] _parameters)
        {
            if (__instance.type == BuildingType.Assembler && _parameters?.Length == SlotBlockLength)
                __instance.parameters = (int[])_parameters.Clone();
        }

        [HarmonyPatch(typeof(BuildingParameters), nameof(BuildingParameters.ToParamsArray))]
        [HarmonyPostfix, HarmonyBefore(DSPCorePlugin.PluginGuid)]
        private static void PreserveLegacySlots(BuildingParameters __instance, ref int[] _parameters, ref int _paramCount)
        {
            if (__instance.type != BuildingType.Assembler || __instance.parameters?.Length != SlotBlockLength) return;
            _parameters = (int[])__instance.parameters.Clone();
            _paramCount = SlotBlockLength;
        }

        [HarmonyPatch(typeof(BuildingParameters), nameof(BuildingParameters.PasteToFactoryObject))]
        [HarmonyPostfix, HarmonyBefore(DSPCorePlugin.PluginGuid)]
        private static void PasteLegacySlots(BuildingParameters __instance, bool __result, int objectId, PlanetFactory factory)
        {
            if (__result && __instance.type == BuildingType.Assembler) ApplySlots(factory, objectId, __instance.parameters);
        }

        [HarmonyPatch(typeof(BuildingParameters), nameof(BuildingParameters.ApplyPrebuildParametersToEntity))]
        [HarmonyPostfix, HarmonyBefore(DSPCorePlugin.PluginGuid)]
        private static void ApplyLegacySlots(int entityId, int[] parameters, PlanetFactory factory) => ApplySlots(factory, entityId, parameters);

        // 原版蓝图仍会直接比较枚举。实体和预建体分支加载这两个操作数的顺序相反。
        [HarmonyPatch(typeof(BuildingParameters), nameof(BuildingParameters.CopyFromFactoryObject))]
        [HarmonyPatch(typeof(BuildingParameters), nameof(BuildingParameters.CopyFromBuildPreview))]
        [HarmonyPatch(typeof(BuildingParameters), nameof(BuildingParameters.PasteToFactoryObject))]
        [HarmonyPatch(typeof(BuildingParameters), nameof(BuildingParameters.CanPasteToFactoryObject))]
        [HarmonyPatch(typeof(BuildingParameters), nameof(BuildingParameters.ApplyPrebuildParametersToEntity))]
        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> MatchAssemblerRecipes(IEnumerable<CodeInstruction> instructions)
        {
            var machineType = AccessTools.Field(typeof(PrefabDesc), nameof(PrefabDesc.assemblerRecipeType));
            var recipeType = AccessTools.Field(typeof(BuildingParameters), nameof(BuildingParameters.recipeType));
            var machineFirst = AccessTools.Method(typeof(GameEnums), nameof(GameEnums.CanMachineTypeUseRecipeType));
            var recipeFirst = AccessTools.Method(typeof(MegaAssemblerPatches), nameof(CanUseRecipe));
            var code = new List<CodeInstruction>(instructions);
            for (int i = 0; i < code.Count - 1; i++)
            {
                if (!code[i].LoadsField(machineType)) continue;
                bool reversed = i + 3 < code.Count && code[i + 2].LoadsField(recipeType);
                int branchIndex = i + (reversed ? 3 : 1);
                CodeInstruction branch = code[branchIndex];
                bool equal = branch.opcode == OpCodes.Beq || branch.opcode == OpCodes.Beq_S;
                if (!equal && branch.opcode != OpCodes.Bne_Un && branch.opcode != OpCodes.Bne_Un_S) continue;
                branch.opcode = equal ? OpCodes.Brtrue : OpCodes.Brfalse;
                code.Insert(branchIndex, new CodeInstruction(OpCodes.Call, reversed ? machineFirst : recipeFirst));
                i = branchIndex;
            }
            return code;
        }

        private static bool CanUseRecipe(ERecipeType recipe, ERecipeType machine) =>
            GameEnums.CanMachineTypeUseRecipeType(machine, recipe);
    }
}
