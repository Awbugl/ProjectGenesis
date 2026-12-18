using System;
using System.Collections.Generic;
using System.Linq;
using DSPCore;
using ProjectGenesis.Utils;

namespace ProjectGenesis.Patches
{
    internal static partial class ModifyPlanetTheme
    {
        internal static void RegisterPlanetThemes(ModContext mod)
        {
            // 主菜单重新加载会重建 DSPCore 缓存，同一主题的煤矿加成只计算一次。
            var applied = new HashSet<ThemeProto>();
            mod.ModifyAllPlanetThemes(theme =>
            {
                if (!applied.Add(theme)) return;
                if (theme.PlanetType == EPlanetType.Gas) GasGiantModify(theme);
                else
                {
                    ModifyTerrestrialResources(theme);
                    if (theme.WaterItemId == ProtoID.I水) theme.WaterItemId = ProtoID.I海水;
                }
            });

            mod.ModifyPlanetTheme(8, theme =>
            {
                if (theme.PlanetType == EPlanetType.Gas) return;
                theme.WaterItemId = ProtoID.I水;
                theme.Distribute = EThemeDistribute.Interstellar;
            });
            mod.ModifyPlanetTheme(12, theme =>
            {
                if (theme.PlanetType == EPlanetType.Gas) return;
                theme.WaterItemId = ProtoID.I硝酸;
                theme.WaterHeight = -0.1f;
                theme.Distribute = EThemeDistribute.Interstellar;
                theme.oceanMat = LDB.themes.Select(22).oceanMat;
            });
            mod.ModifyPlanetTheme(24, theme =>
            {
                if (theme.PlanetType == EPlanetType.Gas) return;
                theme.WaterItemId = ProtoID.I甲烷;
                theme.WaterHeight = -0.1f;
                theme.Distribute = EThemeDistribute.Interstellar;
                theme.oceanMat = LDB.themes.Select(16).oceanMat;
            });
        }

        private static void GasGiantModify(ThemeProto theme)
        {
            if (theme.GasItems.Length != 2) return;

            if (theme.GasItems[0] == ProtoID.I可燃冰 && theme.GasItems[1] == ProtoID.I氢)
            {
                float hydrogen = theme.GasSpeeds[1];
                theme.SetGasGiantResources(new[] { ProtoID.I氢, ProtoID.I甲烷, ProtoID.I氨 },
                    new[] { hydrogen, hydrogen * 0.7f, hydrogen * 0.6f });
            }
            else if (theme.GasItems[0] == ProtoID.I氢 && theme.GasItems[1] == ProtoID.I重氢)
            {
                float hydrogen = theme.GasSpeeds[0];
                float deuterium = theme.GasSpeeds[1];
                if (deuterium > 0.15f)
                {
                    var helium = (float)Maths.Clamp(0.2f - deuterium, 0.01f, deuterium - 0.01f);
                    theme.SetGasGiantResources(new[] { ProtoID.I氢, ProtoID.I重氢, ProtoID.I氦 },
                        new[] { hydrogen - helium, deuterium, helium });
                }
                else
                {
                    float total = deuterium < 0.1f ? 0.2f : 0.3f;
                    var helium = (float)Maths.Clamp(total - deuterium, deuterium + 0.02f, hydrogen - 0.01f);
                    theme.SetGasGiantResources(new[] { ProtoID.I氢, ProtoID.I氦, ProtoID.I重氢 },
                        new[] { hydrogen - helium, helium, deuterium });
                }
            }
        }

        private static void AddRareVeins(ThemeProto theme, ThemeData value)
        {
            if (value.RareVeins.Length == 0) return;

            // GenerateVeins 按条目依次抽取。同种矿已有规则时，保留两次抽取和后续随机序列。
            if (theme.RareVeins != null && theme.RareVeins.Intersect(value.RareVeins).Any())
            {
                theme.RareVeins = theme.RareVeins.Concat(value.RareVeins).ToArray();
                theme.RareSettings = theme.RareSettings.Concat(value.RareSettings).ToArray();
                return;
            }

            float[] settings = value.RareSettings;
            for (int i = 0; i < value.RareVeins.Length; i++)
            {
                int offset = i * 4;
                theme.SetRareVein(value.RareVeins[i], settings[offset], settings[offset + 1], settings[offset + 2], settings[offset + 3]);
            }
        }

        internal static void ModifyTerrestrialResources(ThemeProto theme)
        {
            float wind = theme.Wind;
            if (ThemeDatas.TryGetValue(theme.ID, out ThemeData value))
            {
                theme.GasItems = wind == 0 ? Array.Empty<int>() : value.GasItems;
                theme.GasSpeeds = wind == 0 ? Array.Empty<float>() : value.GasSpeedFactors.Select(factor => wind * factor).ToArray();

                AddRareVeins(theme, value);
            }
            else if (theme.GasItems == null || theme.GasItems.Length == 0)
            {
                if (theme.PlanetType == EPlanetType.Ocean)
                {
                    theme.GasItems = new[] { ProtoID.I氮, ProtoID.I氧 };
                    theme.GasSpeeds = new[] { wind * 0.7f, wind * 0.18f };
                }
                else
                {
                    theme.GasItems = new[] { ProtoID.I二氧化碳 };
                    theme.GasSpeeds = new[] { wind * 0.8f };
                }
            }

            // 戈壁和火山灰没有铁、铝，戈壁还没有铜。其余主题的铝矿取铁铜均值。
            if (theme.ID == 12 || theme.ID == 13)
            {
                theme.SetVeinDistribution((int)EVeinType.Iron, 0, 0f, 0f);
                if (theme.ID == 12) theme.SetVeinDistribution((int)EVeinType.Copper, 0, 0f, 0f);
                theme.SetVeinDistribution((int)AddVeinPatches.Aluminum, 0, 0f, 0f);
            }
            else
            {
                theme.SetVeinDistribution((int)AddVeinPatches.Aluminum,
                    (At(theme.VeinSpot, 0) + At(theme.VeinSpot, 1)) / 2,
                    (At(theme.VeinCount, 0) + At(theme.VeinCount, 1)) / 2,
                    (At(theme.VeinOpacity, 0) + At(theme.VeinOpacity, 1)) / 2);
            }

            const int coal = (int)EVeinType.Coal - 1;
            if (theme.GasItems.Contains(ProtoID.I氧))
                theme.SetVeinDistribution((int)EVeinType.Coal, At(theme.VeinSpot, coal) + 1,
                    At(theme.VeinCount, coal) * 1.1f, At(theme.VeinOpacity, coal));
            else
                theme.SetVeinDistribution((int)EVeinType.Coal, 0, 0f, 0f);

            // 部分扩展主题没有提供完整的铁铜分布。
            static T At<T>(T[] values, int index) => values != null && index < values.Length ? values[index] : default;
        }
    }
}
