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
    /// 芙蓉石的长年隔绝
    /// 攻击命中目标时，额外造成&a（30%攻击力）点伤害并向目标施加该增益。
    /// </summary>
    public class B_Koakuma_Boss_P_5 : Buff, IP_Hit//, IP_SkillUse_Target
    {
        public int Damage_Num = 30;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            if (this.BChar.Info.Ally)
            {
                Damage_Num = 10;
                this.PlusPerStat.Damage = 10;
                this.PlusStat.RES_CC = 10;
                this.PlusStat.RES_DEBUFF = 10;
                this.PlusStat.RES_DOT = 10;
            }
            else
            {
                this.PlusPerStat.Damage = 30;
                this.PlusStat.RES_CC = 30;
                this.PlusStat.RES_DEBUFF = 30;
                this.PlusStat.RES_DOT = 30;
            }
        }
        public override void BuffStat()
        {
            base.BuffStat();
            if (this.BChar.Info.Ally)
            {
                this.PlusDamageTick = (int)(this.BChar.GetStat.atk * 0.3);
            }
            //if (BattleSystem.instance != null)
            //{
            //    this.ExtendAdd();
            //}
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", ((int)(this.BChar.GetStat.atk * Damage_Num / 100)).ToString()).Replace("&b", Damage_Num.ToString()).Replace("&c", ((int)(this.BChar.GetStat.atk * 0.6)).ToString());
        }
        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            this.BChar.Heal(this.BChar, (int)(this.BChar.GetStat.atk * Damage_Num / 100), false);
        }
        //public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        //{
        //    if (DMG != 0)
        //    {
        //        hit.Damage(this.BChar, (int)(this.BChar.GetStat.atk * Damage_Num / 100), false, true);
        //        hit.BuffAdd("B_Koakuma_Boss_P_5", this.BChar);
        //    }
        //    //if (!hit.BuffFind("B_Koakuma_P_5_1"))
        //    //{
        //    //}
        //}
        //void ExtendAdd()
        //{
        //    foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
        //    {
        //        if (skill.Master == this.BChar && skill.ExtendedFind<SE_Koakuma_P_5_2>() == null)
        //        {
        //            skill.ExtendedAdd("SE_Koakuma_P_5_2");
        //        }
        //    }
        //}
    }
}