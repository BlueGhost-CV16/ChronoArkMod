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
	/// 蓝宝石的
	/// 造成的治疗效果增加20%。
	/// </summary>
    public class B_Koakuma_P_2_0 : Buff, IP_HealChange
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusStat.AggroPer = -50;
        }
        public void HealChange(BattleChar Healer, BattleChar HealedChar, ref int HealNum, bool Cri, ref bool Force)
        {
            if (Healer == this.BChar)
            {
                HealNum += (int)(HealNum * 0.2);
            }
        }
    }
}