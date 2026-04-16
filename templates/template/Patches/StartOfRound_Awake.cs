using HarmonyLib;

namespace Harmony._ModTemplate.Patches;

[HarmonyPatch(typeof(StartOfRound), nameof(StartOfRound.Awake))]
internal static class StartOfRound_Awake
{
    private static void Postfix()
    {
        Harmony__ModTemplate.Logger.LogInfo("Hello, World!");
    }
}
