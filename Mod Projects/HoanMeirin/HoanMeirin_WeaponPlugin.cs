using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using GameDataEditor;
using I2.Loc;
using DarkTonic.MasterAudio;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;
using ChronoArkMod.ModData;
using HarmonyLib;
using Mono.Cecil;
using System.Reflection;
using System.Reflection.Emit;
using TMPro;
using System.Windows.Markup;
using ChronoArkMod.ModData.Settings;
using TileTypes;
using UnityEngine.Experimental.UIElements.StyleEnums;
using Curse;

namespace HoanMeirin
{
    [HarmonyPatch]
    [HarmonyPatch(typeof(CampAnvilEvent))]
    public static class HoanMeirin_WeaponPlugin
    {
        [HarmonyPrefix]
        [HarmonyPatch("B1Fuc")]
        public static bool B1Fuc_Prefix(CampAnvilEvent __instance)
        {
            if (!__instance.CombineBtn.interactable || __instance.InventoryItems[0] == null || __instance.InventoryItems[1] == null)
            {
                return false;
            }
            if (__instance.InventoryItems.Find((ItemBase a) => a.itemkey == "HoanMeirin_DragonStarKnife") != null &&
              __instance.InventoryItems.Find((ItemBase a) => a.itemkey == "HoanMeirin_DragonStar") != null)
            {
                if (__instance.InventoryItems[0] is Item_Passive || __instance.InventoryItems[1] is Item_Passive)
                {
                    return false;
                }
                //Item_Equip item_Equip_Knife = null;
                //Item_Equip item_Equip_Star = null;
                //if (__instance.InventoryItems[0].itemkey == "HoanMeirin_DragonStarKnife")
                //{
                //    item_Equip_Knife = __instance.InventoryItems[0] as Item_Equip;
                //    item_Equip_Star = __instance.InventoryItems[1] as Item_Equip;
                //}
                //else
                //{
                //    item_Equip_Star = __instance.InventoryItems[0] as Item_Equip;
                //    item_Equip_Knife = __instance.InventoryItems[1] as Item_Equip;
                //}
                MasterAudio.PlaySound("Anvil");
                InventoryManager.Reward(ItemBase.GetItem("HoanMeirin_DragonStarKnife_0"));
                __instance.DelItem(0);
                __instance.DelItem(1);
                PlayData.TSavedata.AnvilCount--;
                if (PlayData.TSavedata.AnvilCount <= 0)
                {
                    for (int k = 0; k < __instance.Align.transform.childCount; k++)
                    {
                        Object.Destroy(__instance.Align.transform.GetChild(k).gameObject);
                    }
                }
                return false;
            }
            else
            {
                return true;
            }
        }
        [HarmonyPrefix]
        [HarmonyPatch("ShowCombinePer")]
        public static bool ShowCombinePer_Prefix(CampAnvilEvent __instance)
        {
            if (__instance.InventoryItems.Find((ItemBase a) => a.itemkey == "HoanMeirin_DragonStarKnife") != null &&
              __instance.InventoryItems.Find((ItemBase a) => a.itemkey == "HoanMeirin_DragonStar") != null)
            {
                __instance.CombineInfoText.gameObject.SetActive(value: true);
                __instance.CombinePerText.gameObject.SetActive(value: true);
                __instance.CombinePerText.text = Misc.InputColor(ItemBase.GetItem("HoanMeirin_DragonStarKnife_0").GetName, "FFB900FF");
                return false;
            }
            else
            {
                return true;
            }
        }
        [HarmonyPostfix]
        [HarmonyPatch("FixedUpdate")]
        public static void FixedUpdate_Prefix(CampAnvilEvent __instance)
        {
            if (__instance.InventoryItems[0] == null || __instance.InventoryItems[1] == null)
            {
                return;
            }
            if (__instance.InventoryItems.Find((ItemBase a) => a.itemkey == "HoanMeirin_DragonStarKnife") != null &&
              __instance.InventoryItems.Find((ItemBase a) => a.itemkey == "HoanMeirin_DragonStar") != null)
            {
                if (__instance.InventoryItems[0] is Item_Equip && __instance.InventoryItems[1] is Item_Equip)
                {
                    __instance.CombineInfoText.gameObject.SetActive(value: true);
                    __instance.CombinePerText.gameObject.SetActive(value: true);
                    __instance.CombineBtn.interactable = true;
                }
            }
        }
    }
}
