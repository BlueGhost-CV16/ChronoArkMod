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
	/// 谷物神的允诺
	/// 本场战斗中，[枯萎]的施加可以超过上限。
	/// 超过上限的[枯萎]会在回合结束时以三分之一的伤害结算，随后移除超过上限的[枯萎]。
	/// </summary>
    public class B_AkiMinoriko_R_2_S : Buff, IP_BuffAdd, IP_BuffAddAfter, IP_TurnEnd
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            if (addedbuff.BuffData.Key == "B_AkiMinoriko_P_T" && BuffTaker.BuffFind("B_AkiMinoriko_P_T"))
            {
                this.MainBuff = BuffTaker.BuffReturn("B_AkiMinoriko_P_T");
                if (this.MainBuff.StackNum >= this.MainBuff.BuffData.MaxStack)
                {
                    this.OutOfMax = true;
                    this.LastStackBuff = this.MainBuff.StackInfo[this.MainBuff.StackNum - 1];
                }
            }
        }
        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (OutOfMax)
            {
                this.MainBuff.StackInfo.Insert(this.MainBuff.StackNum - 1, this.LastStackBuff);
                this.MainBuff.BuffStatUpdate();
            }
            this.OutOfMax = false;
        }
        public void TurnEnd()
        {
            foreach (BattleChar battleChar in BattleSystem.instance.EnemyList)
            {
                if (!battleChar.BuffFind("B_AkiMinoriko_P_T"))
                {
                    continue;
                }
                this.MainBuff = battleChar.BuffReturn("B_AkiMinoriko_P_T");
                if (this.MainBuff.StackNum <= this.MainBuff.BuffData.MaxStack)
                {
                    continue;
                }
                int num = this.MainBuff.StackNum - this.MainBuff.BuffData.MaxStack;
                int turn = this.MainBuff.StackInfo[this.MainBuff.StackNum - 1].RemainTime;
                int dmg = this.MainBuff.DotDMGView();
                //Debug.Log("num : " + num + " turn : " + turn + " dmg : " + dmg);
                battleChar.Damage(this.BChar, dmg / this.MainBuff.StackNum * num * turn / 2, false, true);
                for (int i = 0; i < num; i++)
                {
                    this.MainBuff.SelfStackDestroy();
                }
            }
        }
        private Buff MainBuff;
        private bool OutOfMax;
        private StackBuff LastStackBuff;
    }
}