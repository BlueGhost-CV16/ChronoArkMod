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
	/// 华符「彩光莲华掌」
	/// 基于暴击率与额外暴击伤害以及本场战斗激活的蓄势次数，进行一次&点伤害的追加攻击。
	/// </summary>
    public class S_HoanMeirin_Ex_R_2 : Skill_Extended, IP_SkillUse_Target
    {
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", ((int)((this.BChar.GetStat.cri + this.BChar.GetStat.PlusCriDmg) * Charged_Count * this.BChar.Info.get_stat.atk / 2 * 0.01f)).ToString());
        }
        public override void Init()
        {
            base.Init();
            if (BattleSystem.instance != null)
            {
                if (BattleSystem.instance.GetBattleValue<BV_HoanMeirin_EX>() != null)
                {
                    //Debug.Log("新建BV");
                    this.Charged_Count = BattleSystem.instance.GetBattleValue<BV_HoanMeirin_EX>().Charged_Count;
                }
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            MasterAudio.PlaySound("S_HoanMeirin_Ex_R_2");
        }
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (SP.SkillData == this.MySkill)
            {
                BattleSystem.DelayInput(this.Ienum(hit));
            }
        }
        public IEnumerator Ienum(BattleChar hit)
        {
            Skill skill = Skill.TempSkill("S_HoanMeirin_Ex_R_2_0", this.BChar, this.BChar.MyTeam);
            Skill_Extended skill_Extended = new Skill_Extended();
            skill_Extended.PlusSkillPerStat.Damage = (int)(this.BChar.GetStat.cri / 2 + (this.BChar.GetStat.PerfectDodge ? 100 : this.BChar.GetStat.dod) / 2) * Charged_Count;
            skill.ExtendedAdd(skill_Extended);
            skill.PlusHit = true;
            skill.FreeUse = true;
            //skill.NoAttackTimeWait = true;
            yield return new WaitForSecondsRealtime(0.1f);
            if (!hit.IsDead)
            {
                this.BChar.ParticleOut(skill, hit);
            }
            yield break;
        }
        private int Charged_Count = 0;
    }
}