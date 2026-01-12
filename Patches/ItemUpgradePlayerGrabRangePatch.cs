using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace SharedUpgrades.Patches
{
    internal class ItemUpgradePlayerGrabRangePatch
    {
        [HarmonyPatch(typeof(ItemUpgradePlayerGrabRange), nameof(ItemUpgradePlayerGrabRange.Upgrade))]
        [HarmonyPrefix]
        private static bool Prefix(ItemUpgradePlayerGrabRange __instance)
        {
            foreach (PlayerAvatar player in SemiFunc.PlayerGetAll())
            {
                PunManager.instance.UpgradePlayerGrabRange(SemiFunc.PlayerGetSteamID(player));
            }
            return false;
        }
    }
}
