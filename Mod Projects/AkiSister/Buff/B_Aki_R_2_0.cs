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
    /// 秋日的消亡
    /// 如果自身拥有[秋日]，自身施加[枯萎]时，额外施加1层[凋零]。
    /// </summary>
    public class B_Aki_R_2_0 : Buff, IP_BuffAdd
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            if (BuffUser == this.BChar && addedbuff.BuffData.Key == "B_AkiMinoriko_P_T" && this.BChar.BuffFind("B_AkiMinoriko_4_S"))
            {
                BuffTaker.BuffAdd("B_AkiSizuha_P_T", this.BChar);
            }
        }
    }
}