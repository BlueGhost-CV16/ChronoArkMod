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
	/// 秋符「秋霞的芳彩」
	/// 向手中置入1张「牧凋人的杏棠花」。
	/// </summary>
    public class S_AkiSizuha_1 : Skill_Extended_Aki
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (Skill MainSkill in BattleSystem.instance.AllyTeam.Skills)
            {
                if (!EX_AkiSizuha_P.LeafCheck(MainSkill))
                {
                    EX_AkiSizuha_P.LeafAdd(MainSkill);
                    break;
                }
            }
            //EX_AkiSizuha_P.FlowerAdd(this.BChar);
            //EX_AkiSizuha_P.FlowerAdd_Deck(this.BChar);
            //Skill skill = Skill.TempSkill("S_AkiSizuha_P", this.BChar, this.BChar.MyTeam);
            //this.BChar.MyTeam.Skills.Add(skill);
        }
    }
}