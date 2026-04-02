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
	/// 为手中最上面的技能添加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>。
	/// 若目标技能已附带<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>则向下顺延。
	/// 向牌库顶置入1张<color=#D1EEEE>「牧凋人的杏棠花」</color>。
	/// </summary>
    public class S_AkiSizuha_Boss_1 : Skill_Extended_Aki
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
            EX_AkiSizuha_P.FlowerAdd_Deck(this.BChar, 1, true);
            //Skill skill = Skill.TempSkill("S_AkiSizuha_P", this.BChar, this.BChar.MyTeam);
            //this.BChar.MyTeam.Skills.Add(skill);
        }
    }
}