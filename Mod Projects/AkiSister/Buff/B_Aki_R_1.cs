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
    /// 眷爱众生之神
    /// 若自身同时拥有[秋日]、[秋月]与[眷爱众生之神]，该增益提供的属性翻倍，并额外获得[秋日]与[秋月]提供的属性。
    /// 回合结束时，若自身同时拥有[秋意]和[香气]，延长1回合该增益的持续时间。
    /// </summary>
    public class B_Aki_R_1 : Buff, IP_BuffAddAfter, IP_TurnEnd
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void BuffStat()
        {
            base.BuffStat();
            if (Aki())
            {
                this.PlusStat.DMGTaken = -24f;
                this.PlusStat.hit = 24f;
                this.PlusPerStat.Damage = 24;
                this.PlusStat.Strength = true;
                this.PlusStat.RES_DOT = 12f;
                this.PlusStat.dod = 12f;
                this.PlusStat.HEALTaken = 12f;
                this.PlusStat.HIT_DOT = 12f;
                this.PlusPerStat.MaxHP = 12;
            }
            else
            {
                this.PlusStat.DMGTaken = -12f;
                this.PlusStat.hit = 12f;
                this.PlusPerStat.Damage = 12;
            }
        }
        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (BuffTaker == this.BChar && (addedbuff.BuffData.Key == "B_AkiSizuha_4_S" || addedbuff.BuffData.Key == "B_AkiMinoriko_4_S"))
            {
                this.BuffStat();
            }
        }
        private bool Aki()
        {
            return this.BChar.BuffFind("B_AkiSizuha_4_S") && this.BChar.BuffFind("B_AkiMinoriko_4_S");
        }
        public void TurnEnd()
        {
            if (this.BChar.BuffFind("B_AkiSizuha_P_S") && this.BChar.BuffFind("B_AkiMinoriko_P_S"))
            {
                foreach (StackBuff stackBuff in this.StackInfo)
                {
                    if (stackBuff.RemainTime != 0)
                    {
                        stackBuff.RemainTime++;
                    }
                }
            }
        }
    }
}