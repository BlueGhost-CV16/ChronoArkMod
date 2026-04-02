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
	/// 「番薯共鸣」：为手中的所有技能增加「番薯标记」。
	/// 减少手牌中所有带有「番薯标记」的技能1点费用消耗。
	/// </summary>
    public class S_AkiMinoriko_R_3 : Skill_Extended_Aki
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (EX_AkiMinoriko_P.PotatoCheck(this.MySkill))
            {
                foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
                {
                    if (skill != this.MySkill)
                    {
                        EX_AkiMinoriko_P.PotatoAdd(skill);
                        //skill.ExtendedAdd("SE_AkiMinoriko_P");
                    }
                }
            }
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
            {
                if (skill != this.MySkill && EX_AkiMinoriko_P.PotatoCheck(skill))
                {
                    skill.ExtendedAdd(new SE_AkiMinoriko_R_3());
                }
            }
        }
    }
}