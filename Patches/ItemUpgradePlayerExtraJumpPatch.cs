using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace SharedUpgrades.Patches
{
    internal class ItemUpgradePlayerExtraJumpPatch
    {
        [HarmonyPatch(typeof(ItemUpgradePlayerExtraJump), nameof(ItemUpgradePlayerExtraJump.Upgrade))]
        [HarmonyPrefix]
        private static bool Prefix(ItemUpgradePlayerExtraJump __instance)
        {
            foreach (PlayerAvatar player in SemiFunc.PlayerGetAll())
            {
                PunManager.instance.UpgradePlayerExtraJump(SemiFunc.PlayerGetSteamID(player));
            }
            return false;
        }
    }
}
