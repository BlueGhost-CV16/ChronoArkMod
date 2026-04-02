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
namespace HoanMeirin
{
    /// <summary>
    /// 黄震脚
    /// 施加[震地]，如果暴击，转为施加[震晕]。
    /// 蓄势：解除蓄势，并升级为彩华「虹色太极拳」。
    /// </summary>
    public class S_HoanMeirin_7 : Skill_Extended_HoanMeirin, IP_SkillUse_Target
    {
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (SP.SkillData == this.MySkill && Cri)
            {
                BattleSystem.DelayInputAfter(this.BuffAdd(hit));
            }
        }
        //public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        //{
        //    MySkill.MySkill.Effect_Target.Buffs.Clear();
        //    this.TargetBuff.Clear();
        //    Cri = false;
        //    //BattleSystem.DelayInputAfter(this.BuffAdd(Targets, base.HoanMeirin_Charged));
        //}
        private IEnumerator BuffAdd(BattleChar Target)
        {
            foreach (Buff buff in Target.GetBuffs(BattleChar.GETBUFFTYPE.DEBUFF, false))
            {
                foreach (StackBuff stackBuff in buff.StackInfo)
                {
                    if (stackBuff.RemainTime != 0)
                    {
                        stackBuff.RemainTime++;
                    }
                }
            }
            Target.BuffAdd(GDEItemKeys.Buff_B_Common_Rest, this.BChar, PlusTagPer: 120);
            yield return null;
        }
        public override void HoanMeirinCharged()
        {
            base.HoanMeirinCharged();
            //base.HoanMeirin_Charged = false;
            //this.SkillParticleOff();
            SkillChange("S_HoanMeirin_Ex_7");
        }
    }
}