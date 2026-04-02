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
namespace AkiSister
{
	/// <summary>
	/// 金秋之地
	/// 与秋静叶与秋穰子一起筹备收获祭吧！
	/// 选择该事件后，当前区域的BOSS变为“秋姐妹”。
	/// 若已经和当前区域的BOSS结束战斗，此事件无效。
	/// Button
	/// 继续前进。
	/// 驻足观看。
	/// 我来帮你们筹备收获祭吧！
	/// ButtonToolTip
	/// 还没做捏，按了也没反应。
	/// “这片金色的麦田，真是漂亮啊。”
	/// 还没做捏，按了也没反应。
	/// </summary>
    public class RE_AkiSister : RandomEventBaseScript
    {
        public override void EventInit()
        {
            base.EventInit();
            this.m = UnityEngine.Object.FindObjectOfType<MiniBossObject>();
            this.s = UnityEngine.Object.FindObjectOfType<Stage1Events>();
        }
        public override void EventOpen()
        {
            base.EventOpen();
            if (this.m == null || this.s == null)
            {
                this.m = UnityEngine.Object.FindObjectOfType<MiniBossObject>();
                this.s = UnityEngine.Object.FindObjectOfType<Stage1Events>();
            }
            if (!this.Button1Used)
            {
                if (!this.ButtonOFF)
                {
                    base.ButtonOff(1);
                    base.ButtonOff(2);
                    base.ButtonOff(3);
                    this.ButtonOFF = true;
                }
            }
            else
            {
                if (this.Button2Used && this.OpenTimes > 0)
                {
                    if (!this.Button3Used)
                    {
                        ChangeDesc(this.MyUI.MainEventData.OrderStrings[6], false);
                    }
                    else
                    {
                        ChangeDesc(this.MyUI.MainEventData.OrderStrings[7], false);
                        this.MyUI.Content_Inventory.SetActive(true);
                        this.MyUI.Content_NonInventory.SetActive(false);
                        this.MyInven.CreateInven(2, true);
                    }
                    //base.ButtonOff(2);
                    this.Button(3);
                }
                else if (this.Button2Used)
                {
                    this.Button(2);
                }
                else
                {
                    this.Button(1);
                }
                //this.Button(3);
            }
            if (PlayData.TSavedata.GetCustomValue<Boss_AkiSister_Value>() == null)
            {
                PlayData.TSavedata.AddCustomValue(new Boss_AkiSister_Value());
            }
            Boss_AkiSister_Value customValue = PlayData.TSavedata.GetCustomValue<Boss_AkiSister_Value>();
            customValue.eventselect = true;
            if (PlayData.TSavedata.BossClear && !ClearByEvent)
            {
                ChangeDesc(this.MyUI.MainEventData.OrderStrings[13], true);
                EventDisable();
            }
        }
        public void Button(int n)
        {
            Debug.Log("现在按下的是第" + (n - 1) + "个按钮。");
            if (n == 3)
            {
                if (!this.Button3Used)
                {
                    base.ButtonTextChange(n, this.MyUI.MainEventData.OrderStrings[9], this.MyUI.MainEventData.OrderStrings[10]);
                }
                else
                {
                    base.ButtonTextChange(n, this.MyUI.MainEventData.OrderStrings[11], this.MyUI.MainEventData.OrderStrings[12]);
                }
            }
            else
            {
                base.ButtonTextChange(n, this.MyUI.MainEventData.OrderStrings[2 * n - 2], this.MyUI.ButtonTooltips[2 * n - 1].TooltipString);
            }
        }
        public override void UseButton1()
        {
            base.UseButton1();
            this.Button1Used = true;
            InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_Herb));
            ChangeDesc(this.MyUI.MainEventData.OrderStrings[4], false);
            base.ButtonOff(0);
            this.Button(1);
            //this.Button(2);
        }
        public override void UseButton2()
        {
            base.UseButton2();
            this.Button2Used = true;
            this.OpenTimes = 0;
            if (PlayData.TSavedata.GetCustomValue<Boss_AkiSister_Value>() == null)
            {
                PlayData.TSavedata.AddCustomValue(new Boss_AkiSister_Value());
            }
            Boss_AkiSister_Value customValue = PlayData.TSavedata.GetCustomValue<Boss_AkiSister_Value>();
            customValue.RemoveBoss = true;
            ChangeDesc(this.MyUI.MainEventData.OrderStrings[5], false);
            base.ButtonOff(1);
            this.Button(2);
            //base.ButtonOff(2);
        }
        public override void UseButton3()
        {
            base.UseButton3();
            if (this.OpenTimes < 2)
            {
                this.OpenTimes++;
            }
            //else
            //{
            //    ChangeDesc(this.MyUI.MainEventData.OrderStrings[2], false);
            //    this.Button(3);
            //}
            this.MyUI.Delete();
        }
        public override void UseButton4()
        {
            base.UseButton4();
            if (!Button3Used)
            {
                base.ButtonOff(2);
                ChangeDesc(this.MyUI.MainEventData.OrderStrings[7], false);
                this.Button3Used = true;
                this.Button(3);
                this.MyUI.Content_Inventory.SetActive(true);
                this.MyUI.Content_NonInventory.SetActive(false);
                this.MyInven.CreateInven(2, true);
                //CreateInven_Aki(2, true, true);
            }
            else
            {
                if (this.MyInven.InventoryItems[0] != null && this.MyInven.InventoryItems[1] != null)
                {
                    ItemBase Bread = null;
                    ItemBase Herb = null;
                    if (this.MyInven.InventoryItems[0].itemkey == GDEItemKeys.Item_Consume_Bread && this.MyInven.InventoryItems[1].itemkey == GDEItemKeys.Item_Consume_Herb)
                    {
                        Bread = this.MyInven.InventoryItems[0];
                        Herb = this.MyInven.InventoryItems[1];
                    }
                    else if (this.MyInven.InventoryItems[1].itemkey == GDEItemKeys.Item_Consume_Bread && this.MyInven.InventoryItems[0].itemkey == GDEItemKeys.Item_Consume_Herb)
                    {
                        Bread = this.MyInven.InventoryItems[1];
                        Herb = this.MyInven.InventoryItems[0];
                    }
                    if (Bread?.StackCount >= 3 && Herb?.StackCount >= 2)
                    {
                        this.MyInven.DelItem(Bread, 3);
                        this.MyInven.DelItem(Herb, 2);
                        ChangeDesc(this.MyUI.MainEventData.OrderStrings[8], true);
                        InventoryManager.Reward(ItemBase.GetItem("AkiSizuha_Flowers"));
                        Boss_AkiSister_Value customValue = PlayData.TSavedata.GetCustomValue<Boss_AkiSister_Value>();
                        customValue.RemoveBoss = false;
                        base.EventDisable();
                    }
                    else
                    {
                        EffectView.SimpleTextout(this.MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
                    }
                }
            }
        }
        private MiniBossObject m;
        private Stage1Events s;
        public int OpenTimes = 0;
        public int GiveTimes = 0;
        public bool ClearByEvent = false;
        public bool ButtonOFF = false;
        public bool Button1Used = false;
        public bool Button2Used = false;
        public bool Button3Used = false;
    }
}