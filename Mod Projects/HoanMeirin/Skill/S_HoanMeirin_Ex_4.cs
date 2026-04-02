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
    /// 虹符「烈虹真拳」
    /// 额外造成四次相当于40%攻击力的伤害。
    /// </summary>
    public class S_HoanMeirin_Ex_4 : Skill_Extended_HoanMeirin
    {
        public override string DescExtended(string desc)
        {
            //string text;
            return base.DescExtended(desc).Replace("&a", ((int)(this.BChar.Info.get_stat.atk * 0.4f)).ToString());
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (!this.MySkill.PlusHit)
            {
                BattleSystem.DelayInput(this.PlusDamage(Targets));
            }
        }
        public IEnumerator PlusDamage(List<BattleChar> Targets)
        {
            Skill skill = Skill.TempSkill("S_HoanMeirin_Ex_4", this.BChar, this.BChar.MyTeam);
            skill.PlusHit = true;
            skill.FreeUse = true;
            foreach (BattleChar BattleChar in Targets)
            {
                for (int i = 0; i < 4; i++)
                {
                    yield return new WaitForSecondsRealtime(0.1f);
                    this.BChar.ParticleOut(this.MySkill, skill, BattleChar);
                    //BattleChar.Damage(this.BChar, (int)(this.BChar.GetStat.atk * 0.5f), this.BChar.GetCri(BattleChar));
                }
            }
        }
    }
}