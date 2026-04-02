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
	/// 秋符「不人气的神明姐妹」
	/// 恢复3点法力值。
	/// 如果秋静叶存活，向手中置入1张「牧凋人的杏棠花」。
	/// 如果秋瓤子存活，向手中置入1张「收实者的梨樱草」。
	/// </summary>
    public class S_Aki_Lucy1 : Skill_Extended_Aki
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            this.MySkill.Master.MyTeam.AP += 3;
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.Info.KeyData == "AkiSizuha")
                {
                    EX_AkiSizuha_P.FlowerAdd(battleChar);
                    //Skill skill = Skill.TempSkill("S_AkiMinoriko_P", battleChar, battleChar.MyTeam);
                    //battleChar.MyTeam.Skills.Add(skill);
                }
                if (battleChar.Info.KeyData == "AkiMinoriko")
                {
                    EX_AkiMinoriko_P.FlowerAdd(battleChar);
                    //Skill skill = Skill.TempSkill("S_AkiMinoriko_P", battleChar, battleChar.MyTeam);
                    //battleChar.MyTeam.Skills.Add(skill);
                }
            }
        }
    }
}