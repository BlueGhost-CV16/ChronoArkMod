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
	/// 攻击时造成伤害的20%转化为体力值。
	/// 命中目标时，如果目标没有该增益，向目标施加该增益。
	/// 敌人身上的该增益只提供一半的属性与吸血，同时额外拥有&a点（100%攻击力）每回合伤害。
	/// </summary>
    public class B_Koakuma_P_5_1 : Buff, IP_SkillUse_Target
    {
        public int Heal_Num = 20;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            if (!this.BChar.Info.Ally)
            {
                Heal_Num = 10;
                this.PlusPerStat.Damage = 10;
                this.PlusStat.RES_CC = 15;
                this.PlusStat.RES_DEBUFF = 15;
                this.PlusStat.RES_DOT = 15;
            }
            else
            {
                this.PlusPerStat.Damage = 20;
                this.PlusStat.RES_CC = 30;
                this.PlusStat.RES_DEBUFF = 30;
                this.PlusStat.RES_DOT = 30;
            }
        }
        public override void BuffStat()
        {
            base.BuffStat();
            if (!this.BChar.Info.Ally)
            {
                this.PlusDamageTick = (int)this.BChar.GetStat.atk;
            }
            if (BattleSystem.instance != null)
            {
                this.ExtendAdd();
            }
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", Heal_Num.ToString()).Replace("&b", ((int)this.BChar.GetStat.atk).ToString());
        }
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (DMG != 0 && Misc.PerToNum(DMG, Heal_Num) >= 1f)
            {
                this.BChar.Heal(this.BChar, Misc.PerToNum(DMG, Heal_Num), false);
                hit.BuffAdd("B_Koakuma_P_5_1", this.BChar);
            }
            //if (!hit.BuffFind("B_Koakuma_P_5_1"))
            //{
            //}
        }
        void ExtendAdd()
        {
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
            {
                if (skill.Master == this.BChar && skill.ExtendedFind<SE_Koakuma_P_5_2>() == null)
                {
                    skill.ExtendedAdd("SE_Koakuma_P_5_2");
                }
            }
        }
    }
}