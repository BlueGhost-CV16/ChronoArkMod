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
using ChronoArkMod.ModData.Settings;
namespace Youmu
{
	/// <summary>
	/// 西行妖
	/// 可与特殊BOSS-“西行寺幽幽子”战斗
	/// “西行寺幽幽子”代替当前区域的BOSS出场。
	/// 若已经和当前区域的BOSS结束战斗，此事件无效。
	/// Button
	/// 向樱花树之下走去。
	/// 妖梦：“西行妖？为什么这棵树会在这里？我们过去看看吧。”
	/// ButtonToolTip
	/// 与特殊BOSS“西行寺幽幽子”战斗。
	/// 与特殊BOSS“西行寺幽幽子”战斗。
	/// </summary>
    public class Event_SaigyouAyakash:RandomEventBaseScript
    {
        public override void EventInit()
        {
            base.EventInit();
            Youmu_isTeam = false;
            this.m = UnityEngine.Object.FindObjectOfType<MiniBossObject>();
            this.s = UnityEngine.Object.FindObjectOfType<Stage1Events>();
            for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
            {
                if (PlayData.TSavedata.Party[i].KeyData == "Youmu")
                {
                    Youmu_isTeam = true;
                    return;
                }
            }
        }
        public override void EventOpen()
        {
            base.EventOpen();
            Youmu_isTeam = false;
            this.m = UnityEngine.Object.FindObjectOfType<MiniBossObject>();
            this.s = UnityEngine.Object.FindObjectOfType<Stage1Events>();
            for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
            {
                if (PlayData.TSavedata.Party[i].KeyData == "Youmu")
                {
                    Youmu_isTeam = true;
                }
            }
            if (this.m == null || this.s == null)
            {
                this.m = UnityEngine.Object.FindObjectOfType<MiniBossObject>();
                this.s = UnityEngine.Object.FindObjectOfType<Stage1Events>();
            }
            if (this.m != null)
            {
                if (this.m.BossClear)
                {
                    base.ChangeDesc(this.MyUI.MainEventData.OrderStrings[1], true);
                }
                else if (Youmu_isTeam)
                {
                    this.ButtonOff(0);
                    return;
                }
                else
                {
                    this.ButtonOff(1);
                    return;
                }
            }
            else if (this.s != null)
            {
                if (this.s.BossClear)
                {
                    base.ChangeDesc(this.MyUI.MainEventData.OrderStrings[1], true);
                }
                else if (Youmu_isTeam)
                {
                    this.ButtonOff(0);
                    return;
                }
                else
                {
                    this.ButtonOff(1);
                    return;
                }
            }
            else
            {
                base.ChangeDesc(this.MyUI.MainEventData.OrderStrings[1], true);
            }
        }
        public override void UseButton1()
        {
            UIManager.inst.StartCoroutine(this.Co_OnlyEvent());
        }
        public override void UseButton2()
        {
            UIManager.inst.StartCoroutine(this.Co_OnlyEvent());
        }
        private IEnumerator Co_OnlyEvent()
        {
            base.ChangeDesc(this.MyUI.MainEventData.OrderStrings[0], true);
            base.EventDisable();
            yield return new WaitForSeconds(1f);
            this.BattleStart();
            yield break;
        }
        private void BattleStart()
        {
            FieldSystem.instance.BattleAfterDelegate = new FieldSystem.BattleAfterDel(this.AfterBattle);
            FieldSystem.instance.BattleStart(new GDEEnemyQueueData("Yuyuko_Queue"),
              GDEItemKeys.BattleMaps_BattleMap_Crimson, true, false, "", "", false);
            UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
        }
        private void AfterBattle()
        {
            FieldSystem.DelayInput(this.Co_AfterBattle());
        }
        private IEnumerator Co_AfterBattle()
        {
            this.MyUI.Delete();
            while (GameObject.FindGameObjectWithTag("BattleStop"))
            {
                yield return null;
            }
            if (this.m != null)
            {
                this.m.BossClear = true;
            }
            else if (this.s != null)
            {
                this.s.BossClear = true;
            }
            yield return new WaitForSeconds(1f);
            yield break;
        }
        public override bool SpacialApp()
        {
            return SaveManager.NowData.storydata.MainStoryProgress >= 8
              && PlayData.SpalcialRule != GDEItemKeys.SpecialRule_SR_Solo;
        }
        public bool Youmu_isTeam = false;
        private MiniBossObject m;
        private Stage1Events s;
    }
}