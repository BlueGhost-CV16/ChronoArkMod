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
namespace Komachi
{
	/// <summary>
	/// 无惑而生的人灵
	/// 受击后解除。
	/// 解除时，在手中生成1张灵符「无惑而生的人灵」。
	/// </summary>
    public class B_Komachi_P_T_2 : B_Komachi_P_T
    {
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusStat.crihit = (int)this.Usestate_F.GetStat.atk;
        }
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            if (this.Usestate_F.Info.Ally)
            {
                BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Komachi_P_2", this.Usestate_F, this.Usestate_F.MyTeam), true);
            }
        }
    }
}