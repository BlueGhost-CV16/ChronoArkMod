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
namespace Mokou
{
	/// <summary>
	/// 三连星星弹
	/// 本技能会重复释放3次。
	/// </summary>
    public class S_Kaguya_2_2:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
        }
        public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (!this.MySkill.PlusHit)
            {
                base.SkillUseSingleAfter(SkillD, Targets);
                this.SaveTarget = Targets;
                this.flag = true;
                BattleSystem.DelayInput(this.Delay());
            }
        }
        public IEnumerator Delay()
        {
            yield return new WaitForFixedUpdate();
            BattleSystem.DelayInputAfter(this.Del());
            yield break;
        }
        public IEnumerator Del()
        {
            yield return new WaitUntil(() => this.flag);
            yield return new WaitForFixedUpdate();
            int num = 2;
            for (int i = 0; i < num; i++)
            {
                BattleSystem.DelayInputAfter(this.Ienum(num));
            }
            yield return new WaitForFixedUpdate();
            yield break;
        }
        public IEnumerator Ienum(int Num)
        {
            Skill skill = Skill.TempSkill("S_Kaguya_2_2", this.BChar, this.BChar.MyTeam);
            Skill_Extended skill_Extended = new Skill_Extended();
            skill.ExtendedAdd(skill_Extended);
            skill.isExcept = true;
            skill.FreeUse = true;
            skill.PlusHit = true;
            this.BChar.ParticleOut(this.MySkill, skill, this.SaveTarget);
            yield return new WaitForSecondsRealtime(0.2f);
            yield break;
        }
        private List<BattleChar> SaveTarget;
        private bool flag;
    }
}