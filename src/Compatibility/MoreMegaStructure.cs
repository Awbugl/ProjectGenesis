using System;
using System.Collections.Generic;
using BepInEx.Bootstrap;
using DSPCore;
using ProjectGenesis.Utils;

namespace ProjectGenesis.Compatibility
{
    internal static class MoreMegaStructure
    {
        internal const string GUID = "Gnimaerd.DSP.plugin.MoreMegaStructure";
        internal static bool Installed;
        internal static int ComponentId { get; private set; }
        internal static readonly Dictionary<int, int> FastAssembleItems = new Dictionary<int, int>();

        internal static void Register(ModContext mod)
        {
            Installed = Chainloader.PluginInfos.ContainsKey(GUID);
            if (Installed) mod.DataFinalFixes(AdjustRecipes, after: new[] { GUID });
        }

        private static void AdjustRecipes(ProtoPhaseContext data)
        {
            var recipes = new HashSet<RecipeProto>();
            var items = new Dictionary<int, int>();
            foreach (ProtoRegistrationEntry entry in Protos.GetAll())
            {
                if (entry.OwnerModGuid != GUID) continue;
                string key = entry.StableId == null ? null : ProtoStableId.Qualify(GUID, entry.StableId.Key);
                if (entry.Proto is RecipeProto recipe)
                {
                    if (key != null && Protos.TryResolveRecipeId(key, out int id)) recipe = data.FindRecipe(id) ?? recipe;
                    recipes.Add(recipe);
                }
                else if (entry.Proto is ItemProto item)
                {
                    int original = entry.StableId?.PreferredId ?? 0;
                    if (item.IconPath?.EndsWith("/integratedcomponents", StringComparison.OrdinalIgnoreCase) == true) original = 9500;
                    else if (item.IconPath?.EndsWith("/iacomponent", StringComparison.OrdinalIgnoreCase) == true) original = 9487;
                    else if (item.IconPath?.EndsWith("/compoCrystal", StringComparison.OrdinalIgnoreCase) == true) original = 9504;
                    if (original > 0) items[original] = key != null && Protos.TryResolveItemId(key, out int id) ? id : item.ID;
                }
            }

            // 旧版 MMS 给物品保留了 i9500 等图标标签。快速组装配方的唯一原料是多功能集成组件。
            foreach (ItemProto item in LDB.items.dataArray)
            {
                if (item.IconTag?.StartsWith("i", StringComparison.Ordinal) == true &&
                    int.TryParse(item.IconTag.Substring(1), out int original) && original >= 9480 && original <= 9512 &&
                    !items.ContainsKey(original)) items[original] = item.ID;
            }
            int Resolve(int original) => items.TryGetValue(original, out int id) ? id : original;
            ComponentId = Resolve(9500);
            if (!items.ContainsKey(9500))
            {
                foreach (RecipeProto recipe in recipes)
                {
                    if (recipe.Items?.Length != 1 || recipe.Results?.Length != 1 || recipe.Items[0] != recipe.Results[0]) continue;
                    ComponentId = recipe.Results[0];
                    break;
                }
            }
            int assemblyComponent = Resolve(9487);
            int compositeCrystal = Resolve(9504);
            FastAssembleItems.Clear();
            foreach (RecipeProto recipe in LDB.recipes.dataArray)
            {
                if (recipe.Results == null || recipe.Results.Length == 0 || recipe.Items == null) continue;
                int result = recipe.Results[0];
                bool quick = recipe.Items.Length == 1 && recipe.Items[0] == ComponentId;
                bool legacyQuick = quick && (recipe.TimeSpend == 6 || result == ComponentId);
                if (!recipes.Contains(recipe) && !legacyQuick && !IsLegacyRecipe(recipe, result)) continue;

                recipe.Type = (ERecipeType)Utils.ERecipeType.高精度加工;
                for (int i = 0; i < recipe.Items.Length; i++)
                    if (recipe.Items[i] == ProtoID.I氘核燃料棒) recipe.Items[i] = ProtoID.I氘氦混合聚变燃料棒;

                if (result == ComponentId && quick)
                {
                    recipe.Type = (ERecipeType)21;
                    recipe.Items = Array.Empty<int>();
                    recipe.ItemCounts = Array.Empty<int>();
                    recipe.Handcraft = false;
                }
                else if (result == compositeCrystal && recipe.ItemCounts?.Length == 5)
                    recipe.Items = new[] { 5203, 6271, 7707, 1124, 1118 };
                else if (result == assemblyComponent && recipe.Items.Length >= 2 && recipe.ItemCounts?.Length >= 2)
                {
                    recipe.ItemCounts[0] = 2;
                    recipe.ItemCounts[1] = 1;
                    recipe.Items[1] = 6503;
                }
                else if (quick && recipe.ItemCounts?.Length == 1)
                {
                    switch (result)
                    {
                        case ProtoID.I物质重组工厂:
                        case ProtoID.I负熵熔炉:
                        case 2902:
                            recipe.ItemCounts[0] *= 10;
                            break;
                        case 2316:
                        case 2306:
                        case ProtoID.I大抽水机:
                            recipe.ItemCounts[0] *= 5;
                            break;
                        case ProtoID.I巨型精密组装厂:
                        case ProtoID.I巨型对撞机:
                            recipe.ItemCounts[0] = 60;
                            break;
                        default:
                            if (recipe.GridIndex != 9999)
                                foreach (int product in recipe.Results) FastAssembleItems[product] = recipe.ID;
                            break;
                    }
                }
            }
        }

        private static bool IsLegacyRecipe(RecipeProto recipe, int result)
        {
            if (result < 9480 || result > 9512) return false;
            return recipe.IconPath?.StartsWith("Assets/MegaStructureTab/", StringComparison.OrdinalIgnoreCase) == true ||
                   recipe.IconTag?.StartsWith("r5", StringComparison.Ordinal) == true ||
                   LDB.items.Select(result)?.IconTag == "i" + result;
        }
    }
}
