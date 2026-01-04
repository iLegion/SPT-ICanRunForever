using EFT;
using HarmonyLib;

namespace ICanRunForever.Patches
{
    [HarmonyPatch(typeof(Player), "LateUpdate")]
    public class PlayerPatch
    {
        [HarmonyPostfix]
        public static void Postfix(Player __instance)
        {
            if (Plugin.IsModEnabled is { Value: false }) return;
            if (!__instance.IsYourPlayer) return;

            __instance.Physical.Stamina.UpdateStamina((float)__instance.Physical.Stamina.TotalCapacity);
        }
    }
}