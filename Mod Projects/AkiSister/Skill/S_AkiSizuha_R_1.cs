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
	/// 秋符「悲寂秋月与少女之情」
	/// 如果自身拥有[秋意渐浓]，额外施加1层[秋意]。
	/// </summary>
    public class S_AkiSizuha_R_1 : Skill_Extended_Aki
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar.BuffFind("B_AkiSizuha_R_1_S"))
            {
                foreach (BattleChar battleChar in Targets)
                {
                    battleChar.BuffAdd("B_AkiSizuha_P_S", this.BChar);
                }
            }
        }
    }
}