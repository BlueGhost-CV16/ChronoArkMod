using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using DarkTonic.MasterAudio;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using Debug = UnityEngine.Debug;
namespace Koakuma
{
    /// <summary>
    /// 七曜精粹
    /// 每回合开始时，获得1次交换次数。
    /// </summary>
    public class Item_Koakuma_SevenMagicStone : UseitemBase
    {
        public override bool Use()
        {
            this.GetEquip();
            return true;
        }
        private void GetEquip()
        {
            List<ItemBase> list = new List<ItemBase>();
            if (this.CheckEquipAndRelic("Equip_Koakuma_SevenMagicBook"))
            {
                list.Add(ItemBase.GetItem("Equip_Koakuma_SevenMagicBook"));
            }
            if (this.CheckEquipAndRelic("Equip_Koakuma_Sword"))
            {
                list.Add(ItemBase.GetItem("Equip_Koakuma_Sword"));
            }
            if (this.CheckEquipAndRelic("Item_Koakuma_Apatite"))
            {
                list.Add(ItemBase.GetItem("Item_Koakuma_Apatite"));
            }
            list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_EquipPouch));
            list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter_Rare));
            list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookInfinity, 3));
            UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(list, null, false);
        }
        public bool CheckEquipAndRelic(string key)
        {
            foreach (ItemBase itemBase in PartyInventory.InvenM.InventoryItems)
            {
                if (itemBase != null && itemBase.itemkey == key)
                {
                    return false;
                }
            }
            foreach (Character character in PlayData.TSavedata.Party)
            {
                foreach (ItemBase itemBase2 in character.Equip)
                {
                    if (itemBase2 != null && itemBase2.itemkey == key)
                    {
                        return false;
                    }
                }
            }
            foreach (Item_Passive item_Passive in PlayData.Passive)
            {
                if (item_Passive != null && item_Passive.itemkey == key)
                {
                    return false;
                }
            }
            return true;
        }
    }
}