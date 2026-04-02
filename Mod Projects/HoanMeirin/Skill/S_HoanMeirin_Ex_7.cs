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
	/// 彩华「虹色太极拳」
	/// </summary>
    public class S_HoanMeirin_Ex_7 : Skill_Extended_HoanMeirin, IP_SkillUse_Target
    {
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (SP.SkillData == this.MySkill && Cri)
            {
                BattleSystem.DelayInputAfter(this.BuffAdd(hit));
            }
        }
        private IEnumerator BuffAdd(BattleChar Target)
        {
            foreach (Buff buff in Target.GetBuffs(BattleChar.GETBUFFTYPE.DEBUFF, false))
            {
                foreach (StackBuff stackBuff in buff.StackInfo)
                {
                    if (stackBuff.RemainTime != 0)
                    {
                        stackBuff.RemainTime += 2;
                    }
                }
            }
            Target.BuffAdd(GDEItemKeys.Buff_B_Common_Rest, this.BChar, PlusTagPer: 120);
            yield return null;
        }
    }
}