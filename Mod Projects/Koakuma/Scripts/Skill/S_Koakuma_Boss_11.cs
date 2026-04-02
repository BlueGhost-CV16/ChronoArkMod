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
using System.Runtime.InteropServices;
using System.Web.UI;
namespace Koakuma
{
    /// <summary>
    /// 「不止的尾声」
    /// 该技能将对敌人造成50%的痛苦伤害而非治疗。
    /// </summary>
    public class S_Koakuma_Boss_11 : Skill_Extended, IP_ChangeDamageState, IP_DamageChange
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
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
            if (Target.Info.Ally != this.MyChar.Ally)
            {
                return Damage / 2;
            }
            return Damage;
        }
    }
}