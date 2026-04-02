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
namespace Mokou
{
	/// <summary>
	/// 不死鸟之尾
	/// 攻击力+2
	/// 最大生命值+20
	/// 闪避率-30%
	/// 受到的伤害-2
	/// 被攻击概率中幅增加
	/// 被击中时给予攻击者1层烧伤痛苦减益（100%）。如果装备者是藤原妹红，额外给予攻击者和自身1层烧伤痛苦减益（100%）。
	/// 根据装备角色的痛苦成功率增加概率。
	/// </summary>
    public class Mokou_Plume:EquipBase, IP_Hit,/* IP_Dodge, IP_DamageTakeChange,*/ IP_DamageTakeChange_sumoperation
    {
        public override void Init()
        {
            base.Init();
            //this.PlusStat.atk = 2f;
            this.PlusStat.maxhp = 15;
            this.PlusStat.dod = -30f;
            this.PlusStat.HIT_DOT = 20f;
            this.PlusStat.AggroPer = 66;
        }
        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (SP.SkillData.IsDamage && SP.UseStatus.Info.Ally != this.BChar.Info.Ally)
            {
                SP.UseStatus.BuffAdd("B_Mokou_T_1", this.BChar, false, 0, false, -1, false);
                if(this.BChar.Info.KeyData == "Mokou")
                {
                    SP.UseStatus.BuffAdd("B_Mokou_T_1", this.BChar, false, 0, false, -1, false);
                    this.BChar.BuffAdd("B_Mokou_T_1", this.BChar, false, 0, false, -1, false);
                }
            }
        }
        //public void Dodge(BattleChar Char, SkillParticle SP)
        //{
        //    if (Char == this.BChar && SP.SkillData.IsDamage && SP.UseStatus.Info.Ally != this.BChar.Info.Ally && !SP.SkillData.PlusHit)
        //    {
        //        SP.UseStatus.BuffAdd("B_Mokou_T_1", this.BChar, false, (int)(this.BChar.GetStat.HIT_DOT), false, -1, false);
        //        if (this.BChar.Info.KeyData == "Mokou")
        //        {
        //            SP.UseStatus.BuffAdd("B_Mokou_T_1", this.BChar, false, (int)(this.BChar.GetStat.HIT_DOT), false, -1, false);
        //            this.BChar.BuffAdd("B_Mokou_T_1", this.BChar, false, (int)(this.BChar.GetStat.HIT_DOT), false, -1, false);
        //        }
        //    }
        //}
        public IEnumerator Wait()
        {
            yield return new WaitForSeconds(0.5f);
            yield break;
        }
        //public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false,
        //  bool NOEFFECT = false, bool Preview = false)
        //{
        //    if (Hit == this.BChar && Dmg >= 2)
        //    {
        //        return Dmg - 2;
        //    }
        //    else
        //    {
        //        return 0;
        //    }
        //}
        public void DamageTakeChange_sumoperation(BattleChar Hit, BattleChar User, int Dmg, bool Cri, ref int PlusDmg, bool NODEF = false,
            bool NOEFFECT = false, bool Preview = false)
        {
            if (Hit == this.BChar && Dmg >= 3)
            {
                PlusDmg = -2;
            }
            else if (Hit == this.BChar && Dmg == 2)
            {
                PlusDmg = -1;
            }
        }
    }
}