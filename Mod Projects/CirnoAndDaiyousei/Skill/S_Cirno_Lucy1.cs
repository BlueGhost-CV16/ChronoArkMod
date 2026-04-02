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
	/// 冰符「Perfect Glacialist」
	/// 抽取1个技能。
	/// 每有一个友军处于冻结状态，优先抽取1个该友军的技能。
	/// </summary>
    public class S_Cirno_Lucy1:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            this.MySkill.Master.MyTeam.Draw(1);
            foreach (BattleChar BattleChar in BattleSystem.instance.AllyList)
            {
                if (BattleChar.BuffFind("B_Cirno_T_1"))
                {
                    this.MySkill.Master.MyTeam.CharacterDraw(BattleChar);
                }
            }
        }
    }
}