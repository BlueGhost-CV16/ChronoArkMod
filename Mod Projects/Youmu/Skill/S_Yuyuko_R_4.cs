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
	/// 「西行寺无余涅槃」
	/// 该技能将重复释放7次。
	/// 每次释放时同时对所有敌人造成&a（100%攻击力）点的痛苦伤害。
	/// <color=#EfC0CB>华丽的舞蹈与华丽的弹幕，将会带来最华丽的死亡。</color>
	/// </summary>
    public class S_Yuyuko_R_4:Skill_Extended
    {
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", ((int)(this.BChar.Info.get_stat.atk)).ToString());
        }
        public override void Init()
        {
            base.Init();
            this.EnemyPreviewNoArrow = true;
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInput(Damage1(Targets));
            if (!this.MySkill.PlusHit)
            {
                for (int i = 0; i < 6; i++)
                {
                    BattleSystem.DelayInput(this.Plushit(Targets));
                }
            }
        }
        //public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        //{
        //    for (int i = 0; i < 7; i++)
        //    {
        //        BattleSystem.DelayInput(Plushit(hit));
        //        BattleSystem.DelayInput(Damage1(hit));
        //    }
        //    return;
        //}
        public IEnumerator Plushit(List<BattleChar> Targets)
        {
            //yield return new WaitForSecondsRealtime(0.2f);
            yield return new WaitForSecondsRealtime(0.2f);
            Skill skill = this.MySkill.CloneSkill(true, this.BChar, null, false);
            skill.PlusHit = true;
            this.BChar.ParticleOut(skill, Targets);
            yield return null;
            yield break;
        }
        public IEnumerator Damage1(List<BattleChar> Targets)
        {
            foreach (BattleChar battleChar in Targets)
            {
                battleChar.Damage(this.BChar, (int)(this.BChar.Info.get_stat.atk), this.BChar.GetCri(battleChar), true);
            }
            yield break;
        }
    }
}