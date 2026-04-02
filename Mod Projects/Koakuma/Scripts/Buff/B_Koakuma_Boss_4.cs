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
    /// 重伤
    /// 受到治疗后减少1层。
    /// </summary>
    public class B_Koakuma_Boss_4 : Buff, IP_Healed
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusStat.DMGTaken = 15 * base.StackNum;
            this.PlusStat.spd = -(base.StackNum + 1) / 2;
        }
        public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
        {
            if (HealedChar == this.BChar && HealNum > 0)
            {
                this.SelfStackDestroy();
            }
        }

    }
}