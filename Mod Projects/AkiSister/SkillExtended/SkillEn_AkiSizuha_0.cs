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
	/// 根据支付的费用，向手中置入相应数量的「牧凋人的杏棠花」。
	/// 1费及以上的技能
	/// </summary>
    public class SkillEn_AkiSizuha_0 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleChar battleChar = null;
            foreach (BattleChar battleChar2 in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (battleChar2.Info.KeyData == "AkiSizuha")
                {
                    battleChar = battleChar2;
                    break;
                }
            }
            if (battleChar != null)
            {
                EX_AkiSizuha_P.FlowerAdd(battleChar, SkillD.UsedApNum);
                //for (int i = 0; i < SkillD.UsedApNum; i++)
                //{
                //    Skill skill = Skill.TempSkill("S_AkiSizuha_P", battleChar, battleChar.MyTeam);
                //    battleChar.MyTeam.Skills.Add(skill);
                //}
            }
        }
        public override bool CanSkillEnforce(Skill MainSkill)
        {
            return MainSkill.AP >= 1;
        }
    }
}