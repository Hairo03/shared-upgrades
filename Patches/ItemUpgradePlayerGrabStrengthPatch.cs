using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace SharedUpgrades.Patches
{
    internal class ItemUpgradePlayerGrabStrengthPatch
    {
        [HarmonyPatch(typeof(ItemUpgradePlayerGrabStrength), nameof(ItemUpgradePlayerGrabStrength.Upgrade))]
        [HarmonyPrefix]
        private static bool Prefix(ItemUpgradePlayerGrabStrength __instance)
        {
            foreach (PlayerAvatar player in SemiFunc.PlayerGetAll())
            {
                PunManager.instance.UpgradePlayerGrabStrength(SemiFunc.PlayerGetSteamID(player));
            }
            return false;
        }
    }
}
