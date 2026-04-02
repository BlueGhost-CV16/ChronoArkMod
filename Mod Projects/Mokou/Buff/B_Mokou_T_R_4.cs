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
namespace Mokou
{
    /// <summary>
    /// 时效「月岩笠的诅咒」
    /// 对妹红造成的伤害降低（20%？），妹红对其的伤害降低（50%？），其他人对其的伤害增加（15%？）。
    /// 击中妹红时，转移1层烧伤痛苦减益到自己身上。
    /// </summary>
    public class B_Mokou_T_R_4 : Buff, IP_DamageTakeChange, IP_DamageChange, IP_DealDamage, IP_Dead, IP_DebuffResist
    {
        public override string DescExtended()
        {
            return this.BuffData?.Description?.Replace("&target", base.Usestate_F.Info.Name);
        }
        public override void Init()
        {
            this.PlusStat.DMGTaken = 15f;
            this.PlusStat.RES_DOT = -15f;
        }
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (SkillD.Master == this.BChar && Target == this.Usestate_F)
            {
                return (int)(Damage * 0.8);
            }
            else
            {
                return Damage;
            }
        }
        public void DealDamage(BattleChar Take, int Damage, bool IsCri, bool IsDot)
        {
            if (Take == this.Usestate_F)
            {
                if (Take.BuffFind("B_Mokou_T_1"))
                {
                    Take.BuffReturn("B_Mokou_T_1").SelfStackDestroy();
                    this.BChar.BuffAdd("B_Mokou_T_1", Take, false, 999, false, -1, false);
                }
            }
        }
        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (Hit == this.BChar && User == this.Usestate_F)
            {
                return (int)(Dmg * 0.5);
            }
            else
            {
                return Dmg;
            }
        }
        public void Dead()
        {
            BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Mokou_R_4", base.Usestate_F, base.Usestate_F.MyTeam), true);
        }
        public override void DestroyByTurn()
        {
            BattleSystem.instance.AllyTeam.Skills_Deck.Add(Skill.TempSkill("S_Mokou_R_4", base.Usestate_F, base.Usestate_F.MyTeam));
            base.DestroyByTurn();
        }
        public void Resist()
        {
            if (!this.BChar.IsDead)
            {
                BattleSystem.instance.AllyTeam.Skills_UsedDeck.Add(Skill.TempSkill("S_Mokou_R_4", base.Usestate_F, base.Usestate_F.MyTeam));
            }
        }
    }
}