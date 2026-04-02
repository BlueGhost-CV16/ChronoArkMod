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
	/// 无视防御，释放时给予所有敌人1层冻伤。
	/// 2费及以上的攻击技能
	/// </summary>
    public class SkillEn_Cirno_0:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            PlusSkillStat.Penetration = 100f;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar BattleChar in BattleSystem.instance.EnemyList)
            {
                BattleChar.BuffAdd("B_Cirno_0", this.BChar);
            }
        }
        public override bool CanSkillEnforce(Skill MainSkill)
        {
            return MainSkill.IsDamage && MainSkill.AP >= 2;
        }
    }
}