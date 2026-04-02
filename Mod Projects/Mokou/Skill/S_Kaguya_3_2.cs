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
	/// 限位激光-自机狙
	/// 对目标重复释放1次。
	/// 自机狙
	/// 优先攻击最后一个出手的技能的角色（露西除外），如果该技能不是攻击技能，命中率大幅降低。
	/// </summary>
    public class S_Kaguya_3_2: S_Kaguya_Basic
    {
        //public bool MainBuffCheck()
        //{
        //    if (this.MainBuff == null)
        //    {
        //        this.MainBuff = (this.BChar.BuffReturn("B_Kaguya_Trace", false) as B_Kaguya_Trace);
        //    }
        //    return this.MainBuff != null;
        //}
        //public override void Init()
        //{
        //    base.Init();
        //    this.MainBuffCheck();
        //}
        //public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        //{
        //    if (this.MainBuff.Skill_isHeal)
        //    {
        //        //Debug.Log("使用不是攻击技能，命中率降低");
        //        skill_Extended.PlusSkillStat.hit = -50f;
        //        skill_Extended.CanMultyStack = false;
        //        SkillD.ExtendedAdd(skill_Extended);
        //    }
        //}
        public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        {
            if (this.MainBuffCheck() && this.MainBuff.Skill_isHeal)
            {
                //Debug.Log("使用不是攻击技能，命中率降低");

                skill_Extended.PlusSkillStat.hit = -80f;
                skill_Extended.CanMultyStack = false;
                SkillD.ExtendedDelete(skill_Extended.Name);
            }
            base.SkillUseSingle(SkillD, Targets);
            if (!this.MySkill.PlusHit)
            {
                base.SkillUseSingleAfter(SkillD, Targets);
                this.SaveTarget = Targets[0];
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
            int num = 1;
            for (int i = 0; i < num; i++)
            {
                BattleSystem.DelayInputAfter(this.Ienum(num));
            }
            yield return new WaitForFixedUpdate();
            yield break;
        }
        public IEnumerator Ienum(int Num)
        {
            Skill skill = Skill.TempSkill("S_Kaguya_3_2", this.BChar, this.BChar.MyTeam);
            //Skill_Extended skill_Extended = new Skill_Extended();
            if(this.MainBuff.Skill_isHeal)
            {
                //Debug.Log("使用不是攻击技能，命中率降低");
                skill_Extended.PlusSkillStat.hit = -80f;
                skill.ExtendedAdd(skill_Extended);
            }
            skill.isExcept = true;
            skill.FreeUse = true;
            skill.PlusHit = true;
            if (this.SaveTarget.IsDead)
            {
                this.BChar.ParticleOut(this.MySkill, skill, this.BChar.BattleInfo.EnemyList.Random(this.BChar.GetRandomClass().Main));
            }
            else
            {
                this.BChar.ParticleOut(this.MySkill, skill, this.SaveTarget);
            }
            yield return new WaitForSecondsRealtime(0.2f);
            yield break;
        }
        //public List<BattleChar> TargetAI(BattleEnemy MyBchar)
        //{
        //    List<BattleChar> list = new List<BattleChar>();
        //    if (this.MainBuffCheck() && this.MainBuff.TagetChar != null)
        //    {
        //        list.Add(this.MainBuff.TagetChar);
        //    }
        //    return list;
        //}
        //public void TargetAIPreview(BattleEnemy MyBchar)
        //{
        //    if (this.MainBuffCheck() && this.MainBuff.TagetChar != null)
        //    {
        //        TargetSelects.OneTarget(this.MainBuff.TagetChar);
        //    }
        //}
        //Skill_Extended skill_Extended = new Skill_Extended();
        //public B_Kaguya_Trace MainBuff;
        private BattleChar SaveTarget;
        private bool flag;
    }
}