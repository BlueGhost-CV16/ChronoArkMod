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
	/// 樱花剑「闪闪散华」
	/// 同时攻击与目标嘲讽状态相同的目标，并再次造成一次大伤害。命中时延后目标行动倒计时2。
	/// </summary>
    public class S_Youmu_Ex_2:S_Youmu_2
    {
        public override string DescExtended(string desc)
        {
            if (!this.MySkill.isExcept)
            {
                return base.DescExtended(desc)?.Replace("&a", "2");
            }
            else
            {
                return base.DescExtended(desc)?.Replace("&a", "1");
            }
        }
        public override bool Terms()
        {
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_2" && BattleSystem.instance != null)
            {
                return !this.MySkill.isExcept ? EX_ability_Youmu.CheckCard(2, this.BChar) : EX_ability_Youmu.CheckCard(1, this.BChar);
            }
            return true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            //Debug.Log("使用了！");
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_2")
            {
                //Debug.Log("使用了樱花闪闪！");
                //if (!this.MySkill.isExcept)
                //{
                    //Debug.Log("消耗符卡层数");
                    this.BChar.BuffAdd("B_Youmu_SC", this.BChar);
                    //EX_ability_Youmu.SpellCardChange(2, this.BChar);
                //}
                Skill skill = Skill.TempSkill("S_Youmu_Ex_2", this.BChar, this.BChar.MyTeam);
                skill.isExcept = true;
                //skill.NotCount = true;
                skill.AutoDelete = 2;
                BattleSystem.instance.AllyTeam.Add(skill, true);
                //Debug.Log("添加樱花闪闪");
                BattleSystem.DelayInputAfter(Remove());
            }
        }
        public IEnumerator Remove()
        {
            yield return null;
            if (!this.MySkill.isExcept)
            {
                //Debug.Log("消耗符卡层数");
                //this.BChar.BuffAdd("B_Youmu_SC", this.BChar);
                //EX_ability_Youmu.SpellCardChange(2, this.BChar);
                BattleSystem.DelayInput(UseSuperCard(this.BChar, 2));
            }
            else
            {
                BattleSystem.DelayInput(UseSuperCard(this.BChar, 1));
            }
            //Debug.Log("符卡释放结束");
            if (this.BChar.BuffFind("B_Youmu_SC", true))
            {
                this.BChar.BuffRemove("B_Youmu_SC", true);
            }
            yield break;
        }
        //public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        //{
        //    this.BChar.BuffAdd("B_Youmu_SC", this.BChar);
        //}
        //public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        //{
        //    //if (this.BChar.BuffFind("B_Youmu_SC", true))
        //    //{
        //    //    this.BChar.BuffRemove("B_Youmu_SC", true);
        //    //}
        //}
    }
}