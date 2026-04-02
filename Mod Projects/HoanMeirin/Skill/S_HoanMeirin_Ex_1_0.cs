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
	/// 彩符「彩光风铃」
	/// 如果只有一个目标，必定暴击。
	/// 如果暴击，重复释放一次。
	/// 蓄势：解除蓄势，并升级为彩符「彩光风铃」。
	/// </summary>
    public class S_HoanMeirin_Ex_1_0 : Skill_Extended_HoanMeirin, IP_DamageChange, IP_SkillUse_Target
    {
        private bool Single = false;
        private bool Cri_Hit = false;
        private List<BattleChar> targets = new List<BattleChar>();
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            this.Single = Targets.Count == 1;
            this.Cri_Hit = false;
            targets = Targets;
        }
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (SkillD == this.MySkill && !View && Single)
            {
                Cri = true;
            }
            return Damage;
        }
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (SP.SkillData == this.MySkill && Cri && !SP.SkillData.PlusHit && !Cri_Hit)
            {
                this.Cri_Hit = true;
                Skill skill = Skill.TempSkill("S_HoanMeirin_Ex_1_0", this.BChar, this.BChar.MyTeam);
                skill.PlusHit = true;
                skill.FreeUse = true;
                if (Single)
                {
                    Skill_Extended skill_Extended = new Skill_Extended();
                    skill_Extended.PlusSkillStat.cri = 100;
                    skill.ExtendedAdd(skill_Extended);
                }
                //skill.NoAttackTimeWait = true;
                BattleSystem.DelayInput(this.Ienum(this.MySkill, skill, targets));
                //this.BChar.ParticleOut(skill, Target);
            }
        }
        public IEnumerator Ienum(Skill MainSkill, Skill skill, List<BattleChar> hit)
        {
            yield return new WaitForSecondsRealtime(0.1f);
            foreach (BattleChar b in hit)
            {
                if (!b.IsDead)
                {
                    this.BChar.ParticleOut(MainSkill, skill, hit);
                    break;
                }
            }
            yield break;
        }
        public override void HoanMeirinCharged()
        {
            base.HoanMeirinCharged();
            //base.HoanMeirin_Charged = false;
            //this.SkillParticleOff();
            SkillChange("S_HoanMeirin_Ex_1_1");
        }
    }
}