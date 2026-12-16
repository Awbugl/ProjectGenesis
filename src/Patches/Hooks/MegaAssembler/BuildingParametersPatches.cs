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

        internal static void RegisterBlueprints(ModContext mod) => mod.Blueprint(mod.Guid + ".slots",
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
    }
}
