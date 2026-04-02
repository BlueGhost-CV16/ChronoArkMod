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
using NLog.Targets;
using Spine;
namespace HoanMeirin
{
    /// <summary>
    /// 烈虹拳
    /// 额外造成两次相当于35%攻击力的伤害。
    /// 三次伤害中，如果造成了暴击，以倒计时1的形式释放烈虹拳-里拳。
    /// 蓄势：解除蓄势，并升级为虹符「烈虹真拳」。
    /// </summary>
    public class S_HoanMeirin_4 : Skill_Extended_HoanMeirin, IP_SkillUse_Target
    {
        public override string DescExtended(string desc)
        {
            //string text;
            return base.DescExtended(desc).Replace("&a", ((int)(this.BChar.Info.get_stat.atk * 0.25f)).ToString());
        }
        //private bool Cri_Hit = false;
        private bool Used = true;
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            //Cri_Hit = false;
            Used = false;
            if (!this.MySkill.PlusHit)
            {
                BattleSystem.DelayInput(this.PlusDamage(Targets));
            }
        }
        public IEnumerator PlusDamage(List<BattleChar> Targets)
        {
            foreach (BattleChar BattleChar in Targets)
            {
                Skill skill = Skill.TempSkill("S_HoanMeirin_4", this.BChar, this.BChar.MyTeam);
                skill.PlusHit = true;
                skill.FreeUse = true;
                yield return new WaitForSecondsRealtime(0.1f);
                this.BChar.ParticleOut(this.MySkill, skill, BattleChar);
                //bool Cri1 = this.BChar.GetCri(BattleChar);
                //BattleChar.Damage(this.BChar, (int)(this.BChar.GetStat.atk * 0.35f), Cri1);
                yield return new WaitForSecondsRealtime(0.1f);
                this.BChar.ParticleOut(this.MySkill, skill, BattleChar);
                //bool Cri2 = this.BChar.GetCri(BattleChar);
                //BattleChar.Damage(this.BChar, (int)(this.BChar.GetStat.atk * 0.35f), Cri2);
                //if (!Cri_Hit)
                //{
                //    Cri_Hit = Cri1 || Cri2;
                //}
            }
        }
        public IEnumerator PlusHit(BattleChar Target)
        {
            Skill skill = Skill.TempSkill("S_HoanMeirin_4_0", this.BChar, this.BChar.MyTeam);
            skill.Counting = 1;
            BattleSystem.DelayInputAfter(BattleSystem.instance.ForceAction(skill, Target, false, false, false));
            yield return null;
        }
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (SP.SkillData == this.MySkill && Cri && !Used)
            {
                Used = true;
                BattleSystem.DelayInputAfter(this.PlusHit(hit));
            }
        }
        public override void HoanMeirinCharged()
        {
            base.HoanMeirinCharged();
            //base.HoanMeirin_Charged = false;
            //this.SkillParticleOff();
            SkillChange("S_HoanMeirin_Ex_4");
        }
    }
}