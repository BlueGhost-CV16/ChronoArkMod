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
using Spine;
namespace Koakuma
{
    /// <summary>
    /// 「万圣节的烟火恶戏」
    /// 魔力3：以一半的倍率重复释放1次。
    /// 如果魔力不足3点，放逐这个技能。
    /// </summary>
    public class S_Koakuma_8 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar.MagicPower_Change(-3))
            {
                BattleSystem.DelayInput(this.Attack());
            }
            else
            {
                this.MySkill?.Except_Koakuma();
            }
        }
        public IEnumerator Attack()
        {
            yield return new WaitForSecondsRealtime(0.2f);
            Skill skill = this.MySkill.CloneSkill(false, this.BChar);
            skill.FreeUse = true;
            skill.MySkill.Effect_Target.DMG_Base = (int)(0.5 * this.MySkill.MySkill.Effect_Target.DMG_Base);
            skill.MySkill.Effect_Target.DMG_Per = (int)(0.5 * this.MySkill.MySkill.Effect_Target.DMG_Per);
            if (BattleSystem.instance.EnemyList.Count > 0)
            {
                this.BChar.ParticleOut(this.MySkill, skill, BattleSystem.instance.EnemyList.Random(this.BChar.GetRandomClass().Main));
            }
            yield return new WaitForFixedUpdate();
        }
    }
}