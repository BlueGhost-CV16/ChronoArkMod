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
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// Button
	/// ButtonToolTip
	/// </summary>
    public class RE_LettyWhiterockBattle : RandomEventBaseScript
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
            if (this.m != null)
            {
                if (this.m.BossClear)
                {
                    base.ChangeDesc(this.MyUI.MainEventData.OrderStrings[1], true);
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
        private IEnumerator Co_OnlyEvent()
        {
            yield return new WaitForSeconds(1f);
            this.BattleStart();
            yield break;
        }
        private void BattleStart()
        {
            base.ChangeDesc(this.MyUI.MainEventData.OrderStrings[0], true);
            FieldSystem.instance.BattleAfterDelegate = new FieldSystem.BattleAfterDel(this.AfterBattle);
            FieldSystem.instance.BattleStart(new GDEEnemyQueueData("Queue_LettyWhiterock"),
              GDEItemKeys.BattleMaps_BattleMap_Snow, true, false, "", "", false);
            UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
        }
        private void AfterBattle()
        {
            base.EventDisable();
            if (PlayData.TSavedata.GetCustomValue<LettyWhiterockBossBattle>() == null)
            {
                PlayData.TSavedata.AddCustomValue(new LettyWhiterockBossBattle());
            }
            PlayData.TSavedata.GetCustomValue<LettyWhiterockBossBattle>().LettyWhiterockBattle = true;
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
            return PlayData.SpalcialRule != GDEItemKeys.SpecialRule_SR_Solo;
        }
        private MiniBossObject m;
        private Stage1Events s;
    }
}