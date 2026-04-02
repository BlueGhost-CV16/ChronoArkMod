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
	/// 星气「星脉地转弹」
	/// 该技能只能在沉睡状态下使用。
	/// 如果暴击，额外施加一层[震星]。
	/// 倒计时期间敌人行动倒计时变为0时，向其施放星气「星脉地转弹」。
	/// 命中时，敌人身上每有1层[震星]，自身获得1层[地转]。
	/// </summary>
    public class S_HoanMeirin_Ex_10 : Skill_Extended_HoanMeirin, IP_SkillUse_Target
    {
        public override void Init()
        {
            base.Init();
            this.CountingExtedned = true;
            this.CanUseStun = true;
            this.countedskill = new List<CastingSkill>();
        }
        public override void HandInit()
        {
            base.HandInit();
            this.countedskill = new List<CastingSkill>();
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (this.MySkill.IsNowCounting)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
                {
                    foreach (CastingSkill castingSkill in (battleChar as BattleEnemy).SkillQueue)
                    {
                        if (castingSkill.CastSpeed == 0 && !this.countedskill.Contains(castingSkill))
                        {
                            this.countedskill.Add(castingSkill);
                            //Debug.Log("敌人行动");
                            this.Attack(battleChar);
                        }
                    }
                }
            }
        }
        public void Attack(BattleChar battleChar)
        {
            try
            {
                Skill skill = Skill.TempSkill("S_HoanMeirin_Ex_10", this.BChar, this.BChar.MyTeam);
                skill.PlusHit = true;
                skill.FreeUse = true;
                if (!battleChar.IsDead)
                {
                    this.BChar.ParticleOut(skill, battleChar);
                }
                else
                {
                    if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
                    {
                        this.BChar.ParticleOut(skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(this.BChar.GetRandomClass().Main));
                    }
                }
            }
            catch
            {
            }
        }
        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            base.AttackEffectSingle(hit, SP, DMG, Heal);
            if (SP.SkillData == this.MySkill && hit.BuffFind("B_HoanMeirin_10_T"))
            {
                for (int i = 0; i < hit.BuffReturn("B_HoanMeirin_10_T").StackNum; i++)
                {
                    this.BChar.BuffAdd("B_HoanMeirin_10_S", this.BChar);
                }
            }
        }
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (SP.SkillData == this.MySkill && Cri)
            {
                hit.BuffAdd("B_HoanMeirin_10_T", this.BChar);
            }
        }
        private List<CastingSkill> countedskill = new List<CastingSkill>();
    }
}