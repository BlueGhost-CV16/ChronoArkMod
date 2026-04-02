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
namespace HoanMeirin
{
	/// <summary>
	/// 使目标陷入沉睡，并优先抽取其的一个技能。
	/// 1费及以上的单体治疗技能
	/// </summary>
    public class SE_HoanMeirin_0 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            Targets[0].BuffAdd("B_HoanMeirin_P", this.BChar);
            BattleSystem.instance.AllyTeam.CharacterDraw(Targets[0]);
        }
        public override bool CanSkillEnforce(Skill MainSkill)
        {
            return MainSkill.AP >= 1 && MainSkill.IsHeal && MainSkill.TargetTypeKey == "ally" && base.CanSkillEnforce(MainSkill);
        }
    }
}