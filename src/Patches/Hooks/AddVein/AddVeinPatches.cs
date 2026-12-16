using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using DSPCore;
using HarmonyLib;
using ProjectGenesis.Utils;
using UnityEngine;

// ReSharper disable CommentTypo
// ReSharper disable InconsistentNaming
// ReSharper disable Unity.UnknownResource

namespace ProjectGenesis.Patches
{
    public static partial class AddVeinPatches
    {
        internal const EVeinType Aluminum = (EVeinType)15;
        internal const EVeinType Radioactive = (EVeinType)16;
        internal const EVeinType Niobium = (EVeinType)17;
        internal const EVeinType Sulfur = (EVeinType)18;
        internal const EVeinType Salt = (EVeinType)19;
        internal const EVeinType Tholin = (EVeinType)20;

        internal static int VeinTypeCount => Math.Max((int)Tholin + 1, Veins.GetVeinTypeCount());

        internal static void RegisterVeins(ModContext mod)
        {
            // 存档、主题表和 Galactic Scale 都按固定编号识别矿种。先检查显式占位，避免 DSPCore 回退到其他编号。
            foreach ((int id, VeinDescriptor vein) in Veins.GetAll())
                if (id >= (int)Aluminum && id <= (int)Tholin && vein.PreferredVeinId == id && vein.OwnerModGuid != mod.Guid)
                    throw new InvalidOperationException($"GenesisBook vein ID {id} is reserved by {vein.OwnerModGuid}:{vein.Id}");

            mod.AddVein("aluminum", "铝矿脉", "I铝矿", ProtoID.I铝矿, new Color(0.538f, 0.538f, 0.538f),
                "Assets/texpack/V铝矿脉", "lvkm", preferredVeinId: (int)Aluminum, miningEffect: 25, configure: PreloadVein);
            mod.AddVein("radioactive", "放射性矿脉", "I放射性矿物", ProtoID.I放射性矿物, EffectColors[35],
                "Assets/texpack/V放射晶体矿脉", "fsxkm", preferredVeinId: (int)Radioactive, miningTime: 90,
                miningEffect: 35, modelIndex: 2, configure: PreloadVein);
            mod.AddVein("niobium", "铌矿脉", "I铌矿", ProtoID.I铌矿, new Color(0.113f, 0.130f, 0.140f),
                "Assets/texpack/V铌矿脉", "wukm", preferredVeinId: (int)Niobium, miningTime: 120,
                miningEffect: 34, showInSandbox: false, configure: PreloadVein);
            mod.AddVein("sulfur", "硫矿脉", "I硫矿", ProtoID.I硫矿, EffectColors[36],
                "Assets/texpack/V硫矿脉", "liukm", preferredVeinId: (int)Sulfur, miningTime: 90,
                miningEffect: 36, showInSandbox: false, configure: PreloadVein);
            mod.AddVein("fluorite", "萤石矿脉", "I萤石", ProtoID.I萤石, EffectColors[37],
                "Assets/texpack/V萤石矿脉", "yskm", preferredVeinId: (int)Salt, miningTime: 30,
                miningEffect: 37, modelIndex: 2, showInSandbox: false, configure: PreloadVein);
            mod.AddVein("tholin", "托林矿脉", "I焦油", ProtoID.I焦油, EffectColors[38],
                "Assets/texpack/V托林矿脉", "tlkm", preferredVeinId: (int)Tholin, miningTime: 90,
                miningEffect: 38, modelIndex: 2, showInSandbox: false, configure: PreloadVein);
        }

        private static void PreloadVein(VeinProto vein)
        {
            // DSPCore 写入自定义矿脉时，原版 Preload 和 InitProductionMask 已经执行完毕。
            vein.Preload();
            LDB.items.Select(vein.MiningItem).productionMask |= 4;
        }

        [HarmonyPatch(typeof(PlanetAlgorithm), nameof(PlanetAlgorithm.GenerateVeins))]
        [HarmonyPatch(typeof(PlanetAlgorithm7), nameof(PlanetAlgorithm7.GenerateVeins))]
        [HarmonyPatch(typeof(PlanetAlgorithm11), nameof(PlanetAlgorithm11.GenerateVeins))]
        [HarmonyPatch(typeof(PlanetAlgorithm12), nameof(PlanetAlgorithm12.GenerateVeins))]
        [HarmonyPatch(typeof(PlanetAlgorithm13), nameof(PlanetAlgorithm13.GenerateVeins))]
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> PlanetAlgorithm_GenerateVeins_RemoveVeinPositionBias_Transpiler(
            IEnumerable<CodeInstruction> instructions)
        {
            var matcher = new CodeMatcher(instructions);

            // if (eVeinType != EVeinType.Oil) pos += birthPoint;
            // match the whole statement: since 0.10.35 an earlier "if (eVeinType == EVeinType.Oil)" exists (underwater oil)
            matcher.MatchForward(false, new CodeMatch(OpCodes.Ldloc_S), new CodeMatch(OpCodes.Ldc_I4_7), CodeMatchUtils.Beq,
                new CodeMatch(OpCodes.Ldloc_S), new CodeMatch(OpCodes.Ldloc_S),
                new CodeMatch(OpCodes.Call, AccessTools.Method(typeof(Vector3), "op_Addition")));

            matcher.SetInstructionAndAdvance(new CodeInstruction(OpCodes.Nop)).SetInstructionAndAdvance(new CodeInstruction(OpCodes.Nop))
               .SetOpcodeAndAdvance(OpCodes.Br_S);

            return matcher.InstructionEnumeration();
        }

        [HarmonyPatch(typeof(PlanetAlgorithm), nameof(PlanetAlgorithm.GenerateVeins))]
        [HarmonyPatch(typeof(PlanetAlgorithm11), nameof(PlanetAlgorithm11.GenerateVeins))]
        [HarmonyPatch(typeof(PlanetAlgorithm12), nameof(PlanetAlgorithm12.GenerateVeins))]
        [HarmonyPatch(typeof(PlanetAlgorithm13), nameof(PlanetAlgorithm13.GenerateVeins))]
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> PlanetAlgorithm_GenerateVeins_RemoveHeightLimit_Transpiler(
            IEnumerable<CodeInstruction> instructions)
        {
            var matcher = new CodeMatcher(instructions);

            // float height = data.QueryHeight(pos);
            // if (<height checks>) continue;   (0.10.35 reworked them for underwater oil, subclasses add their own ones)
            // bool tooClose = false;
            matcher.MatchForward(true,
                new CodeMatch(OpCodes.Callvirt, AccessTools.Method(typeof(PlanetRawData), nameof(PlanetRawData.QueryHeight))),
                new CodeMatch(ci => ci.IsStloc()));

            CodeMatcher matcher2 = matcher.Clone();
            matcher2.MatchForward(false, new CodeMatch(OpCodes.Ldc_I4_0), new CodeMatch(OpCodes.Stloc_S));
            Label label = matcher2.Labels.First();

            // 0.10.35+, base algorithm only: vanilla underwater oil, at most kUnderwaterOilPercentage extra oil veins
            // if (eVeinType == EVeinType.Oil && height <= planet.radius - 1f) { underwaterOilCount--; veinCount++; }
            matcher2.MatchForward(false, new CodeMatch(OpCodes.Ldfld, AccessTools.Field(typeof(PlanetData), nameof(PlanetData.radius))),
                new CodeMatch(OpCodes.Ldc_R4, 1f), CodeMatchUtils.Sub, CodeMatchUtils.BgtUn, new CodeMatch(OpCodes.Ldloc_S),
                new CodeMatch(OpCodes.Ldc_I4_1), CodeMatchUtils.Sub, new CodeMatch(OpCodes.Stloc_S), new CodeMatch(OpCodes.Ldloc_S),
                new CodeMatch(OpCodes.Ldc_I4_1), CodeMatchUtils.Add, new CodeMatch(OpCodes.Stloc_S));

            matcher.Advance(1);

            if (matcher2.IsValid)
            {
                // oil keeps the vanilla height checks (so the vanilla underwater oil rules apply), other veins skip them:
                // if (eVeinType != EVeinType.Oil) goto tooClose = false;
                CodeInstruction ldVeinType = matcher.Clone()
                   .MatchForward(false, CodeMatchUtils.LdLoc, new CodeMatch(OpCodes.Ldc_I4_7), CodeMatchUtils.BneUn).Instruction;

                matcher.InsertAndAdvance(new CodeInstruction(ldVeinType.opcode, ldVeinType.operand), new CodeInstruction(OpCodes.Ldc_I4_7),
                    new CodeInstruction(OpCodes.Bne_Un, label));
            }
            else
            {
                // jump from the height store straight to "tooClose = false", skipping every height check
                matcher.InsertAndAdvance(new CodeInstruction(OpCodes.Br, label));
            }

            // if (planet.waterItemId == 0 || height >= planet.radius ...) data.AddVeinData(vein);  ->  always add
            matcher.MatchForward(true,
                new CodeMatch(OpCodes.Ldfld, AccessTools.Field(typeof(PlanetData), nameof(PlanetData.waterItemId))),
                CodeMatchUtils.BrFalse);
            matcher.InsertAndAdvance(new CodeInstruction(OpCodes.Pop));
            matcher.SetOpcodeAndAdvance(OpCodes.Br);

            return matcher.InstructionEnumeration();
        }

        [HarmonyPatch(typeof(PlanetAlgorithm), nameof(PlanetAlgorithm.GenerateVeins))]
        [HarmonyPatch(typeof(PlanetAlgorithm11), nameof(PlanetAlgorithm11.GenerateVeins))]
        [HarmonyPatch(typeof(PlanetAlgorithm12), nameof(PlanetAlgorithm12.GenerateVeins))]
        [HarmonyPatch(typeof(PlanetAlgorithm13), nameof(PlanetAlgorithm13.GenerateVeins))]
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> PlanetAlgorithm_InitialVeins_Transpiler(IEnumerable<CodeInstruction> instructions,
            MethodBase original)
        {
            var matcher = new CodeMatcher(instructions);

            Type type = original.DeclaringType;

            matcher.MatchForward(false, new CodeMatch(OpCodes.Ldarg_0), new CodeMatch(OpCodes.Ldc_I4_2),
                new CodeMatch(OpCodes.Stfld, AccessTools.Field(type, "veinVectorCount")));

            matcher.InsertAndAdvance(new CodeInstruction(OpCodes.Ldarg_0),
                new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(AddVeinPatches), nameof(InitBirthVeinVectors))));

            matcher.Advance(1).SetOpcodeAndAdvance(OpCodes.Ldc_I4_5);

            matcher.MatchForward(true, new CodeMatch(OpCodes.Ldloc_S), new CodeMatch(OpCodes.Ldc_I4_2));

            matcher.SetOpcodeAndAdvance(OpCodes.Ldc_I4_0);

            return matcher.InstructionEnumeration();
        }

        public static void InitBirthVeinVectors(PlanetAlgorithm algorithm)
        {
            algorithm.veinVectorTypes[2] = PlanetModelingManager.veinProtos.Length > (int)Aluminum
                ? Aluminum : EVeinType.Iron;
            algorithm.veinVectors[2] = algorithm.planet.birthResourcePoint2;
            algorithm.veinVectorTypes[3] = EVeinType.Coal;
            algorithm.veinVectors[3] = algorithm.planet.birthResourcePoint3;
            algorithm.veinVectorTypes[4] = EVeinType.Stone;
            algorithm.veinVectors[4] = algorithm.planet.birthResourcePoint4;
        }

        internal static Vector2 Rotate(Vector2 v, float angle)
        {
            float delta = angle * Mathf.PI / 180;

            return new Vector2(v.x * Mathf.Cos(delta) - v.y * Mathf.Sin(delta), v.x * Mathf.Sin(delta) + v.y * Mathf.Cos(delta));
        }

        [HarmonyPatch(typeof(PlanetData), nameof(PlanetData.GenBirthPoints), typeof(PlanetRawData), typeof(int))]
        [HarmonyPostfix]
        public static void PlanetData_GenBirthPoints_Postfix(PlanetData __instance, PlanetRawData rawData, int _birthSeed)
        {
            var dotNet35Random = new DotNet35Random(_birthSeed);
            Pose pose = __instance.PredictPose(85.0);
            Vector3 vector3 = Maths.QInvRotateLF(pose.rotation, __instance.star.uPosition - (VectorLF3)pose.position * 40000.0);
            vector3.Normalize();
            Vector3 x_direction = Vector3.Cross(vector3, Vector3.up).normalized;
            Vector3 y_direction = Vector3.Cross(x_direction, vector3).normalized;
            var num1 = 0;
            const int num2 = 512;

            for (; num1 < num2; ++num1)
            {
                float num3 = (float)(dotNet35Random.NextDouble() * 2.0 - 1.0) * 0.5f;
                float num4 = (float)(dotNet35Random.NextDouble() * 2.0 - 1.0) * 0.5f;
                Vector3 random = vector3 + num3 * x_direction + num4 * y_direction;
                random.Normalize();
                __instance.birthPoint = random * (float)(__instance.realRadius + 0.20000000298023224 + 1.4500000476837158);
                var tmpVector3 = Vector3.Cross(random, Vector3.up);
                x_direction = tmpVector3.normalized;
                tmpVector3 = Vector3.Cross(x_direction, random);
                y_direction = tmpVector3.normalized;

                for (var index = 0; index < 10; ++index)
                {
                    Vector2 rotate_0 = new Vector2((float)(dotNet35Random.NextDouble() * 2.0 - 1.0),
                        (float)(dotNet35Random.NextDouble() * 2.0 - 1.0)).normalized * 0.1f;
                    Vector2 rotate_1 = Rotate(rotate_0, 120);
                    Modify(dotNet35Random, ref rotate_1);
                    Vector2 rotate_2 = Rotate(rotate_0, 240);
                    Modify(dotNet35Random, ref rotate_2);
                    Vector2 rotate_3 = Rotate(rotate_0, 60);
                    Modify(dotNet35Random, ref rotate_3);

                    tmpVector3 = random + rotate_0.x * x_direction + rotate_0.y * y_direction;
                    __instance.birthResourcePoint0 = tmpVector3.normalized;

                    tmpVector3 = random + rotate_1.x * x_direction + rotate_1.y * y_direction;
                    __instance.birthResourcePoint1 = tmpVector3.normalized;

                    tmpVector3 = random + rotate_2.x * x_direction + rotate_2.y * y_direction;
                    __instance.birthResourcePoint2 = tmpVector3.normalized;

                    tmpVector3 = random + rotate_0.x * -2 * x_direction + rotate_0.y * -2 * y_direction;
                    __instance.birthResourcePoint3 = tmpVector3.normalized;

                    tmpVector3 = random + rotate_3.x * 2 * x_direction + rotate_3.y * 2 * y_direction;
                    __instance.birthResourcePoint4 = tmpVector3.normalized;

                    if (QueryHeightsNear(rawData, x_direction, y_direction, __instance.realRadius, random, __instance.birthResourcePoint0,
                        __instance.birthResourcePoint1, __instance.birthResourcePoint2, __instance.birthResourcePoint3,
                        __instance.birthResourcePoint4))
                        return;
                }
            }
        }

        private static void Modify(DotNet35Random dotNet35Random, ref Vector2 vector)
        {
            vector.x += (float)(dotNet35Random.NextDouble() * 2.0 - 1.0) * 0.006f;
            vector.y += (float)(dotNet35Random.NextDouble() * 2.0 - 1.0) * 0.006f;
        }

        private static bool QueryHeights(PlanetRawData rawData, float radius, params Vector3[] points) =>
            points.All(point => rawData.QueryHeight(point) > radius);

        private static bool QueryHeightsNear(PlanetRawData rawData, Vector3 x_vector, Vector3 y_vector, float radius,
            params Vector3[] points)
        {
            // ReSharper disable once LoopCanBeConvertedToQuery
            foreach (Vector3 point in points)
            {
                Vector3 pos1 = point + x_vector * 0.03f;
                Vector3 pos2 = point - x_vector * 0.03f;
                Vector3 pos3 = point + y_vector * 0.03f;
                Vector3 pos4 = point - y_vector * 0.03f;

                if (!QueryHeights(rawData, radius, point, pos1, pos2, pos3, pos4)) return false;
            }

            return true;
        }
    }
}
