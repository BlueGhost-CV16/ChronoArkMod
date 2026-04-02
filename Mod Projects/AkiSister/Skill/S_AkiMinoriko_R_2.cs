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
	/// 枯萎「谷物神的允诺」
	/// 如果自身拥有[谷物神的允诺]，额外施加1层[枯萎]。
	/// </summary>
    public class S_AkiMinoriko_R_2 : Skill_Extended_Aki
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar.BuffFind("B_AkiMinoriko_R_2_S"))
            {
                foreach (BattleChar battleChar in Targets)
                {
                    battleChar.BuffAdd("B_AkiMinoriko_P_T", this.BChar);
                }
            }
        }
    }
}