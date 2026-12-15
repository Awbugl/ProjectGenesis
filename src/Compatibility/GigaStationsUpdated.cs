using BepInEx.Bootstrap;
using DSPCore;

namespace ProjectGenesis.Compatibility
{
    internal static class GigaStationsUpdated
    {
        internal const string GUID = "org.kremnev8.plugin.GigaStationsUpdated";

        internal static void Register(ModContext mod)
        {
            if (!Chainloader.PluginInfos.ContainsKey(GUID)) return;
            mod.Data(RelocateFixedRecipes, after: new[] { GUID });
            mod.DataUpdates(UpdateStations, after: new[] { GUID });
            mod.DataFinalFixes(data => ApplyCollectorPower(), after: new[] { GUID });
        }

        // 通过 Models 声明的采集器在最终数据阶段结束后才有 prefabDesc。
        internal static void ApplyCollectorPower()
        {
            if (!Chainloader.PluginInfos.ContainsKey(GUID)) return;
            ItemProto collector = LDB.items.Select(2112);
            if (collector == null) return;
            PrefabDesc prefab = LDB.models.Select(collector.ModelIndex)?.prefabDesc;
            if (prefab != null && prefab != PrefabDesc.none) prefab.workEnergyPerTick = 0;
        }

        // 固定编号在合并进 LDB 前改好，避免已发布的 DSPCore 原型身份与实际 ID 不一致。
        private static void RelocateFixedRecipes(ProtoPhaseContext data)
        {
            foreach (ProtoRegistrationEntry entry in Protos.GetAll())
            {
                if (entry.StableId != null || !(entry.Proto is RecipeProto recipe) || recipe.ID < 410 || recipe.ID > 412) continue;
                if (!IsStationRecipe(recipe) || data.FindRecipe(recipe.ID + 20) != null) continue;
                int oldId = recipe.ID;
                recipe.ID += 20;
                foreach (TechProto tech in LDB.techs.dataArray)
                {
                    if (tech.UnlockRecipes == null) continue;
                    for (int i = 0; i < tech.UnlockRecipes.Length; i++)
                        if (tech.UnlockRecipes[i] == oldId) tech.UnlockRecipes[i] = recipe.ID;
                }
            }
        }

        private static bool IsStationRecipe(RecipeProto recipe) =>
            recipe.Results?.Length == 1 && recipe.Results[0] >= 2110 && recipe.Results[0] <= 2112;

        private static void UpdateStations(ProtoPhaseContext data)
        {
            for (int i = 0; i < 3; i++)
            {
                ItemProto station = data.FindItem(2110 + i);
                if (station == null) continue;
                station.BuildIndex = 1207 + i;
                if (station.ID == 2112) station.DescFields = new[] { 18, 32, 1, 40 };
            }

            foreach (RecipeProto recipe in LDB.recipes.dataArray)
                if (IsStationRecipe(recipe)) recipe.Type = (ERecipeType)Utils.ERecipeType.标准制造;
        }
    }
}
