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
namespace Youmu
{
	/// <summary>
	/// 转生剑「圆心流转斩」
	/// 重复释放该技能6次。
	/// 重复释放完后使目标获得不可抵抗的保护结界。
	/// </summary>
    public class S_Youmu_Ex_7:S_Youmu_7
    {
        public override bool Terms()
        {
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_7" && BattleSystem.instance != null)
            {
                return EX_ability_Youmu.CheckCard(3, this.BChar);
            }
            return true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            MySkill.MySkill.Effect_Target.Buffs.Clear();
            this.TargetBuff.Clear();
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_7")
            {
                //EX_ability_Youmu.SpellCardChange(3, this.BChar);
                this.BChar.BuffAdd("B_Youmu_SC", this.BChar);
                //base.SkillUseSingle(SkillD, Targets);
                for (int i = 0; i < 5; i++)
                {
                    BattleSystem.DelayInput(Plushit(Targets));
                }
                BattleSystem.DelayInputAfter(Limit(Targets));
            }
        }
        public IEnumerator Plushit(List<BattleChar> Targets)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            if (!Targets[0].IsDead)
            {
                BChar.ParticleOut(MySkill, MySkill, Targets[0]);
            }
            else if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
            {
                BChar.ParticleOut(MySkill, MySkill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
            }
        }
        public IEnumerator Limit(List<BattleChar> Targets)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            if (!Targets[0].IsDead)
            {
                foreach (CastingSkill item in BattleSystem.instance.EnemyCastSkills)
                {
                    if (item.skill.Master == Targets[0])
                    {
                        if (Targets[0] is BattleEnemy && (Targets[0] as BattleEnemy).Boss)
                        {
                            Targets[0].BuffAdd("B_Youmu_Limit_Boss", this.BChar, false, -20, false, -1, false);
                            break;
                        }
                        else
                        {
                            Targets[0].BuffAdd("B_Youmu_Limit", this.BChar, false, -20, false, -1, false);
                            break;
                        }
                    }
                }
            }
            //EX_ability_Youmu.SpellCardChange(3, this.BChar);
            BattleSystem.DelayInput(UseSuperCard(this.BChar, 3));
            if (this.BChar.BuffFind("B_Youmu_SC", true))
            {
                this.BChar.BuffRemove("B_Youmu_SC", true);
            }
        }
        //public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        //{
        //    if (this.BChar.BuffFind("B_Youmu_SC", true))
        //    {
        //        this.BChar.BuffRemove("B_Youmu_SC", true);
        //    }
        //}
    }
}