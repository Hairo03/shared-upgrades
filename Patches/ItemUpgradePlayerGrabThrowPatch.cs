using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace SharedUpgrades.Patches
{
    internal class ItemUpgradePlayerGrabThrowPatch
    {
        [HarmonyPatch(typeof(ItemUpgradePlayerGrabThrow), nameof(ItemUpgradePlayerGrabThrow.Upgrade))]
        [HarmonyPrefix]
        private static bool Prefix(ItemUpgradePlayerGrabThrow __instance)
        {
            foreach (PlayerAvatar player in SemiFunc.PlayerGetAll())
            {
                PunManager.instance.UpgradePlayerThrowStrength(SemiFunc.PlayerGetSteamID(player));
            }
            return false;
        }
    }
}
