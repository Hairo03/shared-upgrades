using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace SharedUpgrades.Patches
{
    internal class ItemUpgradePlayerHealthPatch
    {
        [HarmonyPatch(typeof(ItemUpgradePlayerHealth), nameof(ItemUpgradePlayerHealth.Upgrade))]
        [HarmonyPrefix]
        private static bool Prefix(ItemUpgradePlayerHealth __instance)
        {
            foreach (PlayerAvatar player in SemiFunc.PlayerGetAll())
            {
                PunManager.instance.UpgradePlayerHealth(SemiFunc.PlayerGetSteamID(player));
            }
            return false;
        }
    }
}
