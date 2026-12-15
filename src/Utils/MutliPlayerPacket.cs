using System;
using System.IO;
using DSPCore;
using ProjectGenesis.Patches;
using static ProjectGenesis.ProjectGenesis;

namespace ProjectGenesis.Utils
{
    internal static class MultiplayerPackets
    {
        private const string Slots = MODGUID + "/slots";
        private const string Slot = MODGUID + "/slot";
        private const string Focus = MODGUID + "/planet-focus";
        private const string NewStorage = MODGUID + "/storage/new";
        private const string RemoveStorage = MODGUID + "/storage/remove";
        private const string StorageOrbit = MODGUID + "/storage/orbit";
        private const string PowerNode = MODGUID + "/power/node";
        private const string RemovePower = MODGUID + "/power/remove";
        private const int SlotCount = 12;

        internal static void Register()
        {
            RegisterPacket(Slots, r =>
            {
                int planet = r.ReadInt32();
                int entity = r.ReadInt32();
                var slots = new SlotData[SlotCount];
                for (int i = 0; i < slots.Length; i++) slots[i] = ReadSlot(r);
                MegaAssemblerPatches.SyncSlots((planet, entity), slots);
            });
            RegisterPacket(Slot, r =>
            {
                int planet = r.ReadInt32();
                int entity = r.ReadInt32();
                int index = r.ReadInt32();
                if ((uint)index >= SlotCount) throw new InvalidDataException("Invalid assembler slot.");
                MegaAssemblerPatches.SyncSlot((planet, entity), index, ReadSlot(r));
            });
            RegisterPacket(Focus, r =>
            {
                int planet = r.ReadInt32();
                int index = r.ReadInt32();
                int focus = r.ReadInt32();
                if ((uint)index >= PlanetFocusPatches.FocusMaxCount || (focus != 0 && !PlanetFocusPatches.FocusIds.ContainsKey(focus)))
                    throw new InvalidDataException("Invalid planet focus.");
                PlanetFocusPatches.SyncPlanetFocus(planet, index, focus);
            });
            RegisterPacket(NewStorage, r => QuantumStoragePatches.SyncNewQuantumStorage(r.ReadInt32(), r.ReadInt32(), r.ReadInt32()));
            RegisterPacket(RemoveStorage, r => QuantumStoragePatches.SyncRemoveQuantumStorage(r.ReadInt32(), r.ReadInt32(), r.ReadInt32()));
            RegisterPacket(StorageOrbit, r => QuantumStoragePatches.SyncQuantumStorageOrbitChange(r.ReadInt32(), r.ReadInt32(), r.ReadInt32()));
            RegisterPacket(PowerNode, r => GlobalPowerSupplyPatches.SyncGlobalPowerSupplyNodeId(r.ReadInt32(), r.ReadInt32()));
            RegisterPacket(RemovePower, r => GlobalPowerSupplyPatches.SyncGlobalPowerSupplyRemoved(r.ReadInt32()));
            Multiplayer.RegisterPlanetData(MODGUID + "/planet", MODGUID, ExportPlanetData, ImportPlanetData, autoSyncOnPlanetLoad: true);
        }

        private static void RegisterPacket(string id, Action<BinaryReader> read)
        {
            Multiplayer.RegisterPacket(id, MODGUID, (payload, context) =>
            {
                Multiplayer.Read(payload, read);
                // 客户端已经应用本地操作，主机只转发给其他玩家。
                if (Multiplayer.IsHost && !context.IsLocalEcho && !context.SenderIsHost && context.SenderPlayerId != 0)
                    Multiplayer.SendPacketToOthers(context.SenderPlayerId, id, payload);
            });
        }

        private static void Send(string id, Action<BinaryWriter> write)
        {
            if (Multiplayer.IsMultiplayerActive && !Multiplayer.IsHandlingRemoteRequest)
                Multiplayer.SendPacket(id, Multiplayer.Write(write));
        }

        private static SlotData ReadSlot(BinaryReader r) => new SlotData
        {
            dir = (IODir)r.ReadInt32(),
            beltId = r.ReadInt32(),
            storageIdx = r.ReadInt32(),
            counter = r.ReadInt32(),
        };

        private static void WriteSlot(BinaryWriter w, SlotData slot)
        {
            w.Write((int)slot.dir);
            w.Write(slot.beltId);
            w.Write(slot.storageIdx);
            w.Write(slot.counter);
        }

        internal static void SyncSlotsData(int planet, int entity, SlotData[] slots) => Send(Slots, w =>
        {
            w.Write(planet);
            w.Write(entity);
            foreach (SlotData slot in slots) WriteSlot(w, slot);
        });

        internal static void SyncSlotData(int planet, int index, int entity, SlotData slot) => Send(Slot, w =>
        {
            w.Write(planet);
            w.Write(entity);
            w.Write(index);
            WriteSlot(w, slot);
        });

        internal static void SyncPlanetFocusData(int planet, int index, int focus) => Send(Focus, w =>
        {
            w.Write(planet);
            w.Write(index);
            w.Write(focus);
        });

        internal static void SyncNewQuantumStorageData(int planet, int storage, int orbit) => SendStorage(NewStorage, planet, storage, orbit);
        internal static void SyncRemoveQuantumStorageData(int planet, int storage, int orbit) => SendStorage(RemoveStorage, planet, storage, orbit);
        internal static void SyncQuantumStorageOrbitChangeData(int planet, int storage, int orbit) => SendStorage(StorageOrbit, planet, storage, orbit);

        private static void SendStorage(string id, int planet, int storage, int orbit) => Send(id, w =>
        {
            w.Write(planet);
            w.Write(storage);
            w.Write(orbit);
        });

        internal static void SyncGlobalPowerSupplyNodeIdData(int planet, int node) => Send(PowerNode, w =>
        {
            w.Write(planet);
            w.Write(node);
        });

        internal static void SyncGlobalPowerSupplyRemoveData(int planet) => Send(RemovePower, w => w.Write(planet));

        private static byte[] ExportPlanetData(int planet) => Multiplayer.Write(w =>
        {
            MegaAssemblerPatches.ExportPlanetData(planet, w);
            PlanetFocusPatches.ExportPlanetFocus(planet, w);
            QuantumStoragePatches.ExportPlanetQuantumStorage(planet, w);
            PlanetAtmospherePatches.ExportPlanetData(planet, w);
        });

        private static void ImportPlanetData(int planet, byte[] payload) => Multiplayer.Read(payload, r =>
        {
            MegaAssemblerPatches.ImportPlanetData(r);
            PlanetFocusPatches.ImportPlanetFocus(r);
            QuantumStoragePatches.ImportPlanetQuantumStorage(r);
            PlanetAtmospherePatches.ImportPlanetData(r);
        });
    }
}
