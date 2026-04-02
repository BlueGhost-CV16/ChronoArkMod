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
namespace Koakuma
{
    /// <summary>
    /// 红魔「悲怆第∅乐章」
    /// 每指向 1 个「亡灵之书」，恢复 1 点法力值。
    /// </summary>
    public class S_Koakuma_Knight_P_Music_5 : Skill_Extended, IP_ChangeDamageState, IP_DamageChange
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            this.MySkill.MySkill.Effect_Target.HEAL_Per = 0;
            this.MySkill.MySkill.Effect_Target.DMG_Base = (int)this.BChar.GetStat.reg;
            this.IsHeal = true;
        }
        public void ChangeDamageState(SkillParticle SP, BattleChar Target, int DMG, bool Cri, ref bool ToHeal, ref bool ToPain)
        {
            if (Target.Info.Ally != this.MyChar.Ally)
            {
                ToPain = true;
            }
            else
            {
                ToHeal = true;
            }
        }
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (SkillD == this.MySkill && Target.Info.Ally != this.MyChar.Ally)
            {
                return Damage / 3 * 2;
            }
            return Damage;
        }
    }
}