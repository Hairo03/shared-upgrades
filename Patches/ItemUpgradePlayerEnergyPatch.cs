using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace SharedUpgrades.Patches
{
    internal class ItemUpgradePlayerEnergyPatch
    {
        [HarmonyPatch(typeof(ItemUpgradePlayerEnergy), nameof(ItemUpgradePlayerEnergy.Upgrade))]
        [HarmonyPrefix]
        private static bool Prefix(ItemUpgradePlayerEnergy __instance)
        {
            foreach (PlayerAvatar player in SemiFunc.PlayerGetAll())
            {
                PunManager.instance.UpgradePlayerEnergy(SemiFunc.PlayerGetSteamID(player));
            }
            return false;
        }
    }
}
