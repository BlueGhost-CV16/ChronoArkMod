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
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 冬憩
	/// 抽取3个技能，并冻结抽到的技能的主人。
	/// </summary>
    public class S_Cirno_Lucy2:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.instance.AllyTeam.Draw(3, new BattleTeam.DrawInput(this.Drawinput));
        }
        public void Drawinput(Skill skill)
        {
            skill.Master.BuffAdd("B_Cirno_T_1", skill.Master);
        }
    }
}