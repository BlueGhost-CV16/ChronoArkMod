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
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 冰中剑
	/// 获得“饼干剑”和“冰块”。
	/// Button
	/// 拔剑
	/// ButtonToolTip
	/// 获得“饼干剑”与“冰块”。
	/// </summary>
    public class RE_IceSword:RandomEventBaseScript
    {
        public override void EventOpen()
        {
            base.EventOpen();
            if (PlayData.TSavedata.BossClear)
            {
                this.MyInven.InventoryItems[0] = null;
                base.ChangeDesc(this.MainData.OrderStrings[1], true);
                base.EventDisable();
                return;
            }
            ItemBase item = ItemBase.GetItem("Cirno_CookieSword");
            this.MyInven.InventoryItems[0] = null;
            this.MyInven.AddNewItem(item);
        }
        public override void UseButton1()
        {
            base.UseButton1();
            InventoryManager.Reward(this.MyInven.InventoryItems[0]);
            this.MyInven.DelItem(0);
            base.ChangeDesc(this.MainData.OrderStrings[0], true);
            MasterAudio.PlaySound("PullingSwordout", 1f, null, 0f, null, null, false, false);
            base.EventDisable();
        }
    }
}