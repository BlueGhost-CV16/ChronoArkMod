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
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 「Frost King」
	/// 本场战斗中，自己可以在冻结的状态下行动。攻击敌人时，给予1层冻伤。攻击处于冻结状态下的敌人时，额外造成50%的伤害。
	/// </summary>
    public class B_Cirno_S_R_3:Buff, IP_SkillUse_Target, IP_BuffAdd//, IP_DamageChange
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.Penetration = 100f;
        }
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (SP.SkillData.IsDamage)
            {
                hit.BuffAdd("B_Cirno_0", base.Usestate_F);
            }
        }
        //public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        //{
        //    if (Target.BuffFind("B_Cirno_T_1"))
        //    {
        //        return (int)(Damage * 1.5);
        //    }
        //    else
        //    {
        //        return Damage;
        //    }
        //}
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            if (BuffUser == this.BChar && addedbuff.BuffData.Key == "B_Cirno_0" && BuffTaker.BuffReturn("B_Cirno_0")?.StackNum >= 3)
            {
                BuffTaker.BuffAdd(GDEItemKeys.Buff_B_Control_P, this.BChar);
            }
        }
    }
}