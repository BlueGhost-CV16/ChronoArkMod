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
using BasicMethods;
using NLog.Targets;
namespace Koakuma
{
    /// <summary>
    /// 碑鸣「天琴座镇魂曲」
    /// 放逐目标技能，召唤 1 个「亡灵之书」，并使其以倒计时 2 释放同名技能。
    /// </summary>
    public class S_Koakuma_Knight_P_MagicDevice_3 : Skill_Extended_Koakuma_Knight, IP_DamageChange
    {
        BattleEnemy MainEnemy = new BattleEnemy();
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (Targets[0] is BattleEnemy enemy)
            {
                MainEnemy = enemy;
                foreach (BattleEnemy battleEnemy in BattleSystem.instance.EnemyList)
                {
                    if (battleEnemy != MainEnemy && battleEnemy.istaunt == MainEnemy.istaunt)
                    {
                        Targets.Add(battleEnemy);
                    }
                }
            }
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInput(this.Del(Targets));
        }
        public IEnumerator Del(List<BattleChar> Targets)
        {
            Skill skill = Skill.TempSkill("S_Koakuma_Knight_P_MagicDevice_3", this.BChar, this.BChar.MyTeam);
            this.BChar.ParticleOut(skill, Targets);
            yield return null;
        }
        //public override void Koakuma_KnightConcerto()
        //{
        //    base.Koakuma_KnightConcerto();
        //}
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (SkillD == this.MySkill && Target != MainEnemy)
            {
                return Damage / 2;
            }
            return Damage;
        }
    }
}