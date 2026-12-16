using HarmonyLib;

namespace ProjectGenesis.Patches
{
    internal static class PlatformAchievementPatches
    {
        // DSPCore 的竞争上传策略保留平台成就同步，创世只在本地记录成就。
        [HarmonyPatch(typeof(AchievementSystem), nameof(AchievementSystem.SyncAchievementsToPlatform))]
        [HarmonyPatch(typeof(AchievementSystem), nameof(AchievementSystem.UnlockPlatformAchievement))]
        [HarmonyPatch(typeof(AchievementSystem), nameof(AchievementSystem.SetPlatformAchievementProgress))]
        [HarmonyPrefix]
        [HarmonyPriority(Priority.VeryHigh)]
        public static bool Skip() => false;
    }
}
