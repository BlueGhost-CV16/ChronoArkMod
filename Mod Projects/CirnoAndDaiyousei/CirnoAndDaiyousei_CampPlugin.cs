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

namespace CirnoAndDaiyousei
{
    [HarmonyPatch]
    [HarmonyPatch(typeof(CampAnvilEvent))]
    public static class CirnoAndDaiyousei_CampPlugin
    {
        private static Dictionary<string, string> SpecialWeapon = new Dictionary<string, string>
        {
            {"Cirno_CookieSword", "Cirno_WatermelonSword"},
            {"Cirno_WatermelonSword", "Cirno_ChocolateSword"},
            {"Cirno_ChocolateSword", "Cirno_PopsicleStickSword"},
            {"Cirno_PopsicleStickSword", "Cirno_CirnoSword"}
        };
        private static List<string> SpecialItem = new List<string>
        {
            {"GoldenApple"},
            {"Scrap_0"},
            {"Scrap_1"}
        };
        [HarmonyPrefix]
        [HarmonyPatch("B1Fuc")]
        public static bool B1Fuc_Prefix(CampAnvilEvent __instance)
        {
            if (!__instance.CombineBtn.interactable || __instance.InventoryItems[0] == null || __instance.InventoryItems[1] == null)
            {
                return false;
            }
            if (__instance.InventoryItems.Find((ItemBase a) => SpecialWeapon.Keys.Contains(a.itemkey)) != null)
            {
                if (__instance.InventoryItems[0] is Item_Passive || __instance.InventoryItems[1] is Item_Passive)
                {
                    return false;
                }
                Item_Equip item_Equip_Sword = null;
                ItemBase item_Base = null;
                if (SpecialWeapon.Keys.Contains(__instance.InventoryItems[0].itemkey))
                {
                    item_Equip_Sword = __instance.InventoryItems[0] as Item_Equip;
                    item_Base = __instance.InventoryItems[1];
                }
                else
                {
                    item_Base = __instance.InventoryItems[0];
                    item_Equip_Sword = __instance.InventoryItems[1] as Item_Equip;
                }
                if (__instance.InventoryItems.Find((ItemBase a) => a.itemkey == GDEItemKeys.Item_Consume_GoldenApple) == null && item_Base.ItemClassNum < item_Equip_Sword.ItemClassNum)
                {
                    return false;
                }
                MasterAudio.PlaySound("Anvil");
                InventoryManager.Reward(ItemBase.GetItem(SpecialWeapon[item_Equip_Sword.itemkey]));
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
            if (__instance.InventoryItems.Find((ItemBase a) => SpecialWeapon.Keys.Contains(a.itemkey)) != null)
            {
                __instance.CombineInfoText.gameObject.SetActive(value: true);
                __instance.CombinePerText.gameObject.SetActive(value: true);
                Item_Equip item_Equip_Sword = null;
                if (SpecialWeapon.Keys.Contains(__instance.InventoryItems[0].itemkey))
                {
                    item_Equip_Sword = __instance.InventoryItems[0] as Item_Equip;
                }
                else
                {
                    item_Equip_Sword = __instance.InventoryItems[1] as Item_Equip;
                }
                string text = null;
                switch (item_Equip_Sword.ItemClassNum)
                {
                    case 0:
                        text = "74FF3EFF";
                        break;
                    case 1:
                        text = "96B9FFFF";
                        break;
                    case 2:
                        text = "FF24E3FF";
                        break;
                    case 3:
                        text = "FFB900FF";
                        break;
                    default:
                        text = "FFFFFFFF";
                        break;
                }
                __instance.CombinePerText.text = Misc.InputColor(ItemBase.GetItem(SpecialWeapon[item_Equip_Sword.itemkey]).GetName, text);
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
            if (__instance.InventoryItems.Find((ItemBase a) => SpecialWeapon.Keys.Contains(a.itemkey)) != null)
            {
                if ((__instance.InventoryItems[0] is Item_Equip && __instance.InventoryItems[1] is Item_Equip))
                {
                    Item_Equip item_Equip_Sword = null;
                    Item_Equip item_Equip = null;
                    if (SpecialWeapon.Keys.Contains(__instance.InventoryItems[0].itemkey))
                    {
                        item_Equip_Sword = __instance.InventoryItems[0] as Item_Equip;
                        item_Equip = __instance.InventoryItems[1] as Item_Equip;
                    }
                    else
                    {
                        item_Equip = __instance.InventoryItems[0] as Item_Equip;
                        item_Equip_Sword = __instance.InventoryItems[1] as Item_Equip;
                    }
                    if (item_Equip.ItemClassNum < item_Equip_Sword.ItemClassNum)
                    {
                        __instance.CombineInfoText.gameObject.SetActive(value: false);
                        __instance.CombinePerText.gameObject.SetActive(value: false);
                        __instance.CombineBtn.interactable = false;
                    }
                    else
                    {
                        __instance.CombineInfoText.gameObject.SetActive(value: true);
                        __instance.CombinePerText.gameObject.SetActive(value: true);
                        __instance.CombineBtn.interactable = true;
                    }
                }
                else if (__instance.InventoryItems.Find((ItemBase a) => SpecialItem.Contains(a.itemkey)) != null)
                {
                    __instance.CombineInfoText.gameObject.SetActive(true);
                    __instance.CombinePerText.gameObject.SetActive(true);
                    __instance.CombineBtn.interactable = true;
                }
                else
                {
                    if (__instance.InventoryItems[0].GetType() != __instance.InventoryItems[1].GetType())
                    {
                        __instance.CombineInfoText.gameObject.SetActive(false);
                        __instance.CombinePerText.gameObject.SetActive(false);
                        __instance.CombineBtn.interactable = false;
                    }
                    else
                    {
                        __instance.CombineInfoText.gameObject.SetActive(true);
                        __instance.CombinePerText.gameObject.SetActive(true);
                        __instance.CombineBtn.interactable = true;
                    }
                }
            }
        }
    }
}
