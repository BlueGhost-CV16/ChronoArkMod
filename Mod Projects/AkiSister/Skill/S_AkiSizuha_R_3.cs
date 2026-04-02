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
	/// 「金色传说」
	/// 「红叶标记」：执行该技能效果前，先为手中的所有技能增加「红叶标记」。
	/// 减少手牌中所有带有「红叶标记」的技能1点费用消耗。
	/// </summary>
    public class S_AkiSizuha_R_3 : Skill_Extended_Aki
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (EX_AkiSizuha_P.LeafCheck(this.MySkill))
            {
                foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
                {
                    if (skill != this.MySkill)
                    {
                        EX_AkiSizuha_P.LeafAdd(skill);
                        //skill.ExtendedAdd("SE_AkiSizuha_P");
                    }
                }
            }
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
            {
                if (skill != this.MySkill && EX_AkiSizuha_P.LeafCheck(skill))
                {
                    skill.ExtendedAdd(new SE_AkiSizuha_R_3());
                }
            }
        }
    }
}