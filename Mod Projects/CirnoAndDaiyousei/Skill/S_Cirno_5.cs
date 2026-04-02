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
	/// 冷符「瞬间冷冻光线」
	/// 使用时如果目标拥有3层及以上的冻伤，再次释放1次。
	/// </summary>
    public class S_Cirno_5:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            PlusSkillStat.Penetration = 100f;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (Targets[0].BuffFind("B_Cirno_0") && Targets[0].BuffReturn("B_Cirno_0").StackNum >= 3)
            {
                BattleSystem.DelayInput(Plushit(Targets));
            }
            //else
            //{
            //    BattleSystem.DelayInput(Plushit(Targets));
            //}
        }
        public IEnumerator Plushit(List<BattleChar> Targets)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            Skill skill = Skill.TempSkill("S_Cirno_5", this.BChar, this.BChar.MyTeam);
            Skill_Extended skill_Extended = new Skill_Extended();
            skill_Extended.PlusSkillPerStat.Damage = -(int)Misc.PerToNum((float)skill.MySkill.Effect_Target.DMG_Per, 50f);
            skill.ExtendedAdd(skill_Extended);
            skill.isExcept = true;
            skill.FreeUse = true;
            skill.PlusHit = true;
            if (!Targets[0].IsDead)
            {
                BChar.ParticleOut(this.MySkill, skill, Targets[0]);
            }
            else if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
            {
                BChar.ParticleOut(this.MySkill, skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
            }
        }
    }
}