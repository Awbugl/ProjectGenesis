using System.Collections.Generic;
using DSPCore;
using HarmonyLib;
using UnityEngine;
using static ProjectGenesis.Utils.JsonHelper;

namespace ProjectGenesis.Utils
{
    internal static class JsonDataUtils
    {
        private static readonly Dictionary<RecipeProto, int> OverflowMasks = new Dictionary<RecipeProto, int>();

        internal static void UpdateOverflowMasks(string mode)
        {
            if (OverflowMasks.Count == 0) return;
            bool disableAll = string.Equals(mode, "2", System.StringComparison.Ordinal);
            // 旧版“全开”仍按配方逐项判断可丢弃的产物，不能把主产物也设为可丢弃。
            foreach (var pair in OverflowMasks)
                pair.Key.SetOverflowMask(disableAll ? RecipeOverflowMasks.None : pair.Value);

            // DSPCore 的公开 setter 仅修改声明，设置页应用时还需刷新按 ID 查询的运行时表。
            var runtime = typeof(RecipeProjectionExtensions).Assembly.GetType("DSPCore.RecipeProjectionRuntime", true);
            AccessTools.Method(runtime, "Rebuild").Invoke(null, null);
        }

        internal static void ImportJson(ProtoPhaseContext data, int[] tableID)
        {
            foreach (TechProtoJson json in GetJsonContent<TechProtoJson>("techs"))
            {
                TechProto existing = data.FindTech(json.ID);
                if (existing != null) json.ToProto(existing);
                else data.RegisterTech(json.ToProto());
            }

            foreach (ItemProtoJson json in GetJsonContent<ItemProtoJson>("items_mod"))
            {
                json.GridIndex = GetTableID(json.GridIndex);
                data.RegisterItem(json.ToProto()).SetCargoIconDesc(IconDescUtils.GetIconDesc(json.ID));
            }

            foreach (ItemProtoJson json in GetJsonContent<ItemProtoJson>("items_vanilla"))
            {
                json.GridIndex = GetTableID(json.GridIndex);
                ItemProto item = data.FindItem(json.ID);
                if (item.IconPath != json.IconPath) Icons.RegisterCargoIconDesc(item.ID, IconDescUtils.GetIconDesc(item.ID));
                json.ToProto(item);
            }

            OverflowMasks.Clear();
            foreach (RecipeProtoJson json in GetJsonContent<RecipeProtoJson>("recipes"))
            {
                json.GridIndex = GetTableID(json.GridIndex);
                RecipeProto existing = data.FindRecipe(json.ID);
                RecipeProto recipe = existing != null ? json.ToProto(existing) : data.RegisterRecipe(json.ToProto());
                if (json.Overflow == RecipeOverflowMasks.None) continue;
                OverflowMasks.Add(recipe, json.Overflow);
                if (string.Equals(ProjectGenesis.ProductOverflowEntry.Value, "2", System.StringComparison.Ordinal))
                    recipe.SetOverflowMask(RecipeOverflowMasks.None);
            }

            foreach (TutorialProtoJson json in GetJsonContent<TutorialProtoJson>("tutorials"))
                data.RegisterTutorial(json.ToProto());

            foreach (GoalProtoJson json in GetJsonContent<GoalProtoJson>("goals"))
            {
                GoalProto existing = LDB.goals.Select(json.ID);
                if (existing != null) json.ToProto(existing);
                else data.Register(typeof(GoalProto), json.ToProto());
            }

            // 0.10.35: move the vanilla Dark Fog graviton lens out of occupied GenesisBook grid slots
            if (LDB.items.Exist(ProtoID.I黑雾引力透镜)) LDB.items.Select(ProtoID.I黑雾引力透镜).GridIndex = GetTableID(4717);
            if (LDB.recipes.Exist(ProtoID.R黑雾引力透镜)) LDB.recipes.Select(ProtoID.R黑雾引力透镜).GridIndex = GetTableID(4717);

            int GetTableID(int gridIndex)
            {
                if (gridIndex >= 4000) return (tableID[1] - 4) * 1000 + gridIndex;
                if (gridIndex >= 3000) return (tableID[0] - 3) * 1000 + gridIndex;
                return gridIndex;
            }
        }

        internal static void PrefabDescPostFix()
        {
            foreach (PrefabDescJson json in GetJsonContent<PrefabDescJson>("prefabDescs"))
            {
                if (json.ModelID == ProtoID.M大气采集器) CopyModelUtils.AddAtmosphericCollectStation(json);
                else json.ToPrefabDesc(LDB.models.Select(json.ModelID).prefabDesc);
            }

            PrefabDesc megaPumper = LDB.models.Select(ProtoID.M大抽水机).prefabDesc;
            megaPumper.waterPoints = new[] { Vector3.zero };
            megaPumper.portPoses = new[] { megaPumper.portPoses[0] };
        }

        internal static void ApplyGoalsChild()
        {
            foreach (GoalProtoJson json in GetJsonContent<GoalProtoJson>("goals"))
                LDB.goals.Select(json.ID).Childs = json.Childs ?? System.Array.Empty<int>();
        }
    }
}
