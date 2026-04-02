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
	/// 蓄势：。
	/// 1费及以上单体治疗技能
	/// </summary>
    public class SE_HoanMeirin_1 : Skill_Extended_HoanMeirin
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (HoanMeirin_Charged)
            {
                BattleSystem.instance.AllyTeam.AP++;
                BattleSystem.instance.AllyTeam.CharacterDraw(this.BChar);
            }
        }
        public override bool CanSkillEnforce(Skill MainSkill)
        {
            return MainSkill.AP >= 1 && base.CanSkillEnforce(MainSkill);
        }
    }
}