using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace SharedUpgrades.Patches
{
    internal class ItemUpgradeMapPlayerCountPatch
    {
        [HarmonyPatch(typeof(ItemUpgradeMapPlayerCount), nameof(ItemUpgradeMapPlayerCount.Upgrade))]
        [HarmonyPrefix]
        private static bool Prefix(ItemUpgradeMapPlayerCount __instance)
        {
            foreach (PlayerAvatar player in SemiFunc.PlayerGetAll())
            {
                PunManager.instance.UpgradeMapPlayerCount(SemiFunc.PlayerGetSteamID(player));
            }
            return false;
        }
    }
}
