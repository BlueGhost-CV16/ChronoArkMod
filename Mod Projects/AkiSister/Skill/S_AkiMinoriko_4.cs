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
	/// 秋符「秋日的誓还」
	/// 向手中置入1张「收实者的梨樱草」。
	/// </summary>
    public class S_AkiMinoriko_4 : Skill_Extended_Aki
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            for (int i = BattleSystem.instance.AllyTeam.Skills.Count - 1; i >= 0; i--)
            {
                if (!EX_AkiMinoriko_P.PotatoCheck(BattleSystem.instance.AllyTeam.Skills[i]))
                {
                    EX_AkiMinoriko_P.PotatoAdd(BattleSystem.instance.AllyTeam.Skills[i]);
                    break;
                }
            }
            //EX_AkiMinoriko_P.FlowerAdd(this.BChar);
            //Skill skill = Skill.TempSkill("S_AkiMinoriko_P", this.BChar, this.BChar.MyTeam);
            //this.BChar.MyTeam.Skills.Add(skill);
        }
    }
}