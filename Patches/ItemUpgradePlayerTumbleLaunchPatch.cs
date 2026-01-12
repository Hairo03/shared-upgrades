using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace SharedUpgrades.Patches
{
    internal class ItemUpgradePlayerTumbleLaunchPatch
    {
        [HarmonyPatch(typeof(ItemUpgradePlayerTumbleLaunch), nameof(ItemUpgradePlayerTumbleLaunch.Upgrade))]
        [HarmonyPrefix]
        private static bool Prefix(ItemUpgradePlayerTumbleLaunch __instance)
        {
            foreach (PlayerAvatar player in SemiFunc.PlayerGetAll())
            {
                PunManager.instance.UpgradePlayerTumbleLaunch(SemiFunc.PlayerGetSteamID(player));
            }
            return false;
        }
    }
}
