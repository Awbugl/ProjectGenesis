using DSPCore;
using UnityEngine;
using static ProjectGenesis.Utils.JsonHelper;

namespace ProjectGenesis.Utils
{
    internal static class JsonDataUtils
    {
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

            foreach (RecipeProtoJson json in GetJsonContent<RecipeProtoJson>("recipes"))
            {
                json.GridIndex = GetTableID(json.GridIndex);
                RecipeProto existing = data.FindRecipe(json.ID);
                if (existing != null) json.ToProto(existing);
                else data.RegisterRecipe(json.ToProto());
            }

            foreach (TutorialProtoJson json in GetJsonContent<TutorialProtoJson>("tutorials"))
                data.RegisterTutorial(json.ToProto());

            foreach (GoalProtoJson json in GetJsonContent<GoalProtoJson>("goals"))
            {
                GoalProto existing = LDB.goals.Select(json.ID);
                if (existing != null) json.ToProto(existing);
                else data.Register(typeof(GoalProto), json.ToProto());
            }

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
