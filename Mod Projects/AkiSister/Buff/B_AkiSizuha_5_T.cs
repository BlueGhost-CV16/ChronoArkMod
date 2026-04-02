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
    /// 衰败
    /// 每当自身被施加超过层数上限的[凋零]时，使该减益的持续时间增加1回合。
    /// </summary>
    public class B_AkiSizuha_5_T : Buff, IP_BuffAdd
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusStat.hit = -1f * this.StackInfo[0].RemainTime;
        }
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            if (BuffTaker == this.BChar && addedbuff.BuffData.Key == "B_AkiSizuha_P_T" &&
              BuffTaker.BuffFind("B_AkiSizuha_P_T") && BuffTaker.BuffReturn("B_AkiSizuha_P_T").StackNum >= BuffTaker.BuffReturn("B_AkiSizuha_P_T").BuffData.MaxStack)
            {
                for (int i = 0; i < this.StackInfo.Count; i++)
                {
                    this.StackInfo[i].RemainTime++;
                    this.BuffStatUpdate();
                }
            }
        }
    }
}