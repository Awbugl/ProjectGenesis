using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ProjectGenesis.Patches
{
    public static partial class AddVeinPatches
    {
        private static readonly Dictionary<int, Color> EffectColors = new Dictionary<int, Color>
        {
            { 35, new Color(0.685f, 0.792f, 0.000f) },
            { 36, new Color(0.965f, 0.867f, 0.352f) },
            { 37, new Color(0.941f, 0.941f, 0.941f) },
            { 38, new Color(0.745f, 0.231f, 0.110f) },
        };

        private static ParticleSystem NewParticleSystem()
        {
            EffectEmitterProto effectEmitterProto = LDB.effectEmitters.Select(21);

            return Object.Instantiate(Resources.Load<ParticleSystem>(effectEmitterProto.PrefabPath));
        }

        internal static void SetEffectEmitterProto()
        {
            foreach (KeyValuePair<int, Color> pair in EffectColors)
            {
                ref ParticleSystem system = ref LDB.effectEmitters.Select(pair.Key).emitter;
                system = NewParticleSystem();
                ParticleSystem.MainModule systemMain = system.main;
                systemMain.startColor = pair.Value;
            }
        }

        internal static void AddEffectEmitterProto()
        {
            EffectEmitterProtoSet effectEmitters = LDB.effectEmitters;

            int dataArrayLength = effectEmitters.dataArray.Length;

            EffectEmitterProto[] proto = EffectColors.Select(p => new EffectEmitterProto
            {
                ID = p.Key, Name = "vein-break-" + p.Key,
            }).ToArray();

            Array.Resize(ref effectEmitters.dataArray, dataArrayLength + proto.Length);

            for (var index = 0; index < proto.Length; ++index) effectEmitters.dataArray[dataArrayLength + index] = proto[index];

            effectEmitters.OnAfterDeserialize();
        }
    }
}
