using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using DSPCore;
using HarmonyLib;
using ProjectGenesis.Compatibility;
using ProjectGenesis.Patches;
using ProjectGenesis.Utils;
using UnityEngine;
using static ProjectGenesis.Utils.JsonDataUtils;
using static ProjectGenesis.Utils.CopyModelUtils;
using static ProjectGenesis.Utils.TranslateUtils;
using static ProjectGenesis.Utils.ModifyUpgradeTech;
using static ProjectGenesis.Patches.AddVeinPatches;
using static ProjectGenesis.Patches.ModifyPlanetTheme;
using static ProjectGenesis.Patches.ChemicalRecipeFcolPatches;
using static ProjectGenesis.Compatibility.InstallationCheckPlugin;

namespace ProjectGenesis
{
    [BepInPlugin(MODGUID, MODNAME, VERSION)]
    [BepInDependency(DSPCorePlugin.PluginGuid)]
    [BepInDependency(InstallationCheckPlugin.MODGUID, BepInDependency.DependencyFlags.SoftDependency)]
    public class ProjectGenesis : BaseUnityPlugin, ICoreSaveHandler
    {
        public const string MODGUID = "org.LoShin.GenesisBook";
        public const string MODNAME = "GenesisBook";
        public const string VERSION = GenesisVersion.Version;
        public const string DEBUGVERSION = "";

        public static bool LoadCompleted;
        internal static ManualLogSource logger;
        internal static UIPlanetFocusWindow PlanetFocusWindow;
        internal static int[] TableID;
        internal static string ModPath;
        internal static OptionEntry<bool> HideTechModeEntry, ShowMessageBoxEntry;
        internal static OptionEntry<int> ProductOverflowEntry;
        internal static OptionEntry<float> EmissionScaleEntry;

        public void Awake()
        {
            logger = Logger;
            if (!BepinExVersionMatch) logger.LogError("BepinEx Version is not 5.4.17!");
            logger.LogInfo("GenesisBook Awake");

            var executingAssembly = Assembly.GetExecutingAssembly();
            ModPath = Path.GetDirectoryName(executingAssembly.Location);
            ModContext mod = DspCore.Mod(MODGUID, ModPath, executingAssembly, Config);
            mod.ClaimExclusiveDomain(ExclusiveDomains.VanillaOverhaul,
                "GenesisBook total overhaul of vanilla items, recipes, veins, planets, and tech tree");
            RegisterStrings(mod);
            RegisterOptions(mod);

            mod.MountResourceAssembly(executingAssembly, "ProjectGenesis.assets.sprite.", "Assets/texpack/");
            mod.MountAssetBundle("genesis-models", "Assets/genesis-models/", "Assets/genesis-models");
            mod.MountAssetBundle("genesis-models-lab", "Assets/genesis-models-lab/", "Assets/genesis-models");
            SwapShaderPatches.AddSwapShaderMapping("VF Shaders/Forward/PBR Standard Vein Stone",
                Resources.Load<Shader>("Assets/genesis-models/shaders/PBR Standard Vein Stone COLOR"));
            SwapShaderPatches.AddSwapShaderMapping("VF Shaders/Forward/PBR Standard Vein Metal",
                Resources.Load<Shader>("Assets/genesis-models/shaders/PBR Standard Vein Metal COLOR"));
            SwapShaderPatches.AddSwapShaderMapping("VF Shaders/Forward/PBR Standard Vertex Toggle Lab",
                Resources.Load<Shader>("Assets/genesis-models-lab/shaders/PBR Standard Vertex Toggle Lab REPLACE"));

            Saves.Register(MODGUID, this, CoreLoadOrder.Preload, new DspModSaveImport(Import) { MaxBlockBytes = 64L * 1024 * 1024 });
            Multiplayer.RegisterModSync(MODGUID, VERSION, Export, Import);
            MultiplayerPackets.Register();
            MegaAssemblerPatches.RegisterBlueprints();

            var harmony = new Harmony(MODGUID);
            foreach (Type type in executingAssembly.GetTypes())
                if (type.Namespace?.StartsWith("ProjectGenesis.Patches", StringComparison.Ordinal) == true)
                    harmony.PatchAll(type);

            harmony.PatchAll(typeof(ProjectGenesis));
            Icons.FromResources(MODGUID + ".chemical", MODGUID, "Assets/texpack/T基础化工");
            Icons.FromResources(MODGUID + ".defense", MODGUID, "Assets/texpack/O防御");
            TableID = new[]
            {
                mod.AddTab(MODGUID + ".chemical", ModTextKey("化工页面"), MODGUID + ".chemical").Value,
                mod.AddTab(MODGUID + ".defense", ModTextKey("防御页面"), MODGUID + ".defense").Value,
            };

            mod.Data(data =>
            {
                AddCopiedModelProto(data);
                ImportJson(data, TableID);
            });
            mod.DataUpdates(data =>
            {
                ModifyVeinData();
                AddEffectEmitterProto();
                ModifyPlanetThemeDataVanilla();
                VeinsInitialized = true;
                ModifyUpgradeTeches();
                PrefabDescPostFix();
            });
            GigaStationsUpdated.Register(mod);
            MoreMegaStructure.Register(mod);
            mod.DataFinalFixes(data => FinalizeProtos(), after: new[] { GigaStationsUpdated.GUID, MoreMegaStructure.GUID });
            LoadCompleted = true;
        }

        private static void RegisterOptions(ModContext mod)
        {
            OptionSection options = mod.OptionsSection("config", MODNAME);
            HideTechModeEntry = options.BindBool("HideTechMode", true, "HideTechModeAdditionalText".TranslateFromJsonSpecial(),
                new OptionUi(DisplayName: "HideTechMode".TranslateFromJsonSpecial()));
            ShowMessageBoxEntry = options.BindBool("ShowMessageBox", true, "ShowMessageBoxAdditionalText".TranslateFromJsonSpecial(),
                new OptionUi(DisplayName: "ShowMessageBox".TranslateFromJsonSpecial()));
            ProductOverflowEntry = options.BindIntRange("ProductOverflow", 0, "ProductOverflowAdditionalText".TranslateFromJsonSpecial(),
                0, 2, new OptionUi(DisplayName: "ProductOverflow".TranslateFromJsonSpecial()));
            EmissionScaleEntry = options.BindFloat("EmissionScale", 1f, "EmissionScaleAdditionalText".TranslateFromJsonSpecial(),
                new OptionUi(DisplayName: "EmissionScale".TranslateFromJsonSpecial()));
        }

        public void Export(BinaryWriter w)
        {
            w.Write(VersionNumber());
            MegaAssemblerPatches.Export(w);
            PlanetFocusPatches.Export(w);
            QuantumStoragePatches.Export(w);
            AdvancedLaserPatches.Export(w);
            GlobalPowerSupplyPatches.Export(w);
            PlanetAtmospherePatches.Export(w);
        }

        public void Import(BinaryReader r)
        {
            r.ReadInt32(); // 存档版本号
            MegaAssemblerPatches.Import(r);
            PlanetFocusPatches.Import(r);
            QuantumStoragePatches.Import(r);
            AdvancedLaserPatches.Import(r);
            GlobalPowerSupplyPatches.Import(r);
            PlanetAtmospherePatches.Import(r);
        }

        public void IntoOtherSave()
        {
            MegaAssemblerPatches.IntoOtherSave();
            PlanetFocusPatches.IntoOtherSave();
            QuantumStoragePatches.IntoOtherSave();
            AdvancedLaserPatches.IntoOtherSave();
            GlobalPowerSupplyPatches.IntoOtherSave();
            PlanetAtmospherePatches.IntoOtherSave();
        }

        private static void FinalizeProtos()
        {
            MegaAssemblerPatches.RegisterRecipeTypes();
            VegeProto capsule = LDB.veges.Select(9999);
            capsule.MiningItem = new[] { ProtoID.I铁块, ProtoID.I铜块, ProtoID.I铝块 };
            capsule.MiningCount = new[] { 100, 100, 100 };
            capsule.MiningChance = new[] { 1f, 1f, 1f };
            capsule.Preload();

            LabComponent.matrixPoints = new int[9];
            LabComponent.matrixIds = new[]
            {
                ProtoID.I电磁矩阵, ProtoID.I能量矩阵, ProtoID.I结构矩阵, ProtoID.I信息矩阵,
                ProtoID.I引力矩阵, ProtoID.I宇宙矩阵, ProtoID.I玻色矩阵, ProtoID.I耗散矩阵,
                ProtoID.I奇点矩阵,
            };
            LabComponent.matrixShaderStates = new[]
            {
                0.0f, 11111.2f, 22222.2f, 33333.2f,
                44444.2f, 55555.2f, 66666.2f, 77777.2f,
                88888.2f, 99999.2f,
            };

            ApplyGoalsChild();
            ModifyEnemyHpUpgrade();
            SetMinerMk2Color();
            SetChemicalRecipeFcol();
            SetEffectEmitterProto();
            VFEffectEmitter.Init();

            foreach (TechProto tech in LDB.techs.dataArray)
            {
                if (tech.PreTechsImplicit != null && tech.PreTechs != null)
                    tech.PreTechsImplicit = tech.PreTechsImplicit.Except(tech.PreTechs).ToArray();
                if (tech.UnlockRecipes != null) tech.UnlockRecipes = tech.UnlockRecipes.Distinct().ToArray();
            }

            RefreshVanillaProtos();
            UIBuildMenu.staticLoaded = false;
            UIBuildMenu.StaticLoad();
        }

        // DSPCore 在最终数据回调后才装载资源包模型并重建物品缓存。
        [HarmonyPatch(typeof(VFPreload), nameof(VFPreload.InvokeOnLoadWorkEnded))]
        [HarmonyPostfix, HarmonyAfter(DSPCorePlugin.PluginGuid)]
        private static void RefreshGenesisCaches()
        {
            ModelPostFix();
            GigaStationsUpdated.ApplyCollectorPower();
            if (GameMain.instance != null)
            {
                GameMain.instance.CreateGPUInstancing();
                GameMain.instance.CreateBPGPUInstancing();
                GameMain.instance.CreateStarmapGPUInstancing();
            }

            ref int[] turretNeed = ref ItemProto.turretNeeds[(int)EAmmoType.Bullet];
            turretNeed[1] = ProtoID.I钢芯弹箱;
            turretNeed[2] = ProtoID.I超合金弹箱;
            ItemProto.stationCollectorId = ProtoID.I轨道采集器;
            ItemProto.kFuelAutoReplenishIds = FuelRodPatches.FuelRods;
            ItemPostFix();
            if (MoreMegaStructure.Installed && LDB.items.Select(MoreMegaStructure.ComponentId) is ItemProto component)
                component.isRaw = true;

            StorageComponent.staticLoaded = false;
            StorageComponent.LoadStatic();

            ref MechaMaterialSetting material = ref Configs.builtin.mechaArmorMaterials[21];
            material.itemId = ProtoID.I铌块;
            material.density = 8.57f;
            material.durability = 4.35f;
        }

        // DSPCore 会预加载已注册的原型。原地修改的原版数据须在它重建图标和配方缓存前刷新。
        private static void RefreshVanillaProtos()
        {
            var registered = new HashSet<object>(Protos.GetAll().Select(entry => entry.Proto));
            foreach (MilestoneProto milestone in LDB.milestones.dataArray) milestone.Preload();
            foreach (JournalPatternProto journalPattern in LDB.journalPatterns.dataArray) journalPattern.Preload();
            foreach (VeinProto proto in LDB.veins.dataArray) proto.Preload();
            foreach (TechProto tech in LDB.techs.dataArray)
                if (!registered.Contains(tech)) tech.Preload();

            foreach (ItemProto item in LDB.items.dataArray)
            {
                item.recipes = null;
                item.rawMats = null;
            }
            for (int i = 0; i < LDB.items.dataArray.Length; i++)
            {
                ItemProto item = LDB.items.dataArray[i];
                if (!registered.Contains(item)) item.Preload(i);
            }
            for (int i = 0; i < LDB.recipes.dataArray.Length; i++)
            {
                RecipeProto recipe = LDB.recipes.dataArray[i];
                if (!registered.Contains(recipe)) recipe.Preload(i);
            }
            foreach (TechProto tech in LDB.techs.dataArray)
                if (!registered.Contains(tech)) tech.Preload2();
        }

        internal static void LogInfo(object data) => logger.LogInfo(data);

        internal static int VersionNumber()
        {
            var version = new Version();
            version.FromFullString(VERSION);
            return version.sig;
        }
    }
}
