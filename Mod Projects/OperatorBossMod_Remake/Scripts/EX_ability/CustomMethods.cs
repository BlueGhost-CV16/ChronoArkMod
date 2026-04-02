using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace OperatorBossMod_Remake
{
    public static class CustomMethods
    {
        [Description("获得临时遗物，user是展示的遗物个数。")]
        public static void GetEquip(int ChooseNum = 3)
        {
            SelectItemUI component = UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>();
            List<string> list = new List<string>();
            for (int i = 0; i < PlayData.TSavedata.Passive_Itembase.Count; i++)
            {
                if (PlayData.TSavedata.Passive_Itembase[i] != null)
                {
                    list.Add(PlayData.TSavedata.Passive_Itembase[i].itemkey);
                }
            }
            List<ItemBase> list2 = new List<ItemBase>();
            list2.AddRange(PlayData.GetPassive_NoOverlap(ChooseNum, list, true, true, true));
            list2.ForEach(delegate (ItemBase v)
            {
                v.IsBattleTempItem = true;
            });
            component.Init(list2, GetEquipEffect);
            //if (list2.Count > 0)
            //{
            //    list2[0].IsBattleTempItem = true;
            //    PlayData.TSavedata.Passive_Itembase.Add(list2[0]);
            //    BattleSystem.DelayInputAfter(this.After(list2[0]));
            //}
        }
        private static void GetEquipEffect(ItemBase item)
        {
            item.IsBattleTempItem = true;
            PlayData.TSavedata.Passive_Itembase.Add(item);
            BattleSystem.DelayInputAfter(After(item));
        }
        private static IEnumerator After(ItemBase item)
        {
            yield return new WaitForFixedUpdate();
            if (item is Item_Passive && (item as Item_Passive).ItemScript is IP_BattleStart_Ones iP_BattleStart_Ones)
            {
                iP_BattleStart_Ones?.BattleStart(BattleSystem.instance);
            }
        }
    }
}
