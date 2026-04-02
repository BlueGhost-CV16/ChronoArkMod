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
namespace Komachi
{
    /// <summary>
    /// 专心工作
    /// 造成的伤害增加10%.
    /// 敌人每次解除减益或受到超过层数上限的减益时，额外增加10%。
    /// </summary>
    public class B_Komachi_3 : Buff, IP_DamageChange, IP_DeBuffStackDestroy_Komachi, IP_BuffAdd//, IP_DamageChange_sumoperation
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", Damage_count.ToString());
        }
        //public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
        //{
        //    if (SkillD.Master == this.BChar && !Target.Info.Ally)
        //    {
        //        PlusDamage = Damage * Damage_count / 100;
        //    }
        //}
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (SkillD.Master == this.BChar && !Target.Info.Ally)
            {
                return Damage * (1 + Damage_count / 100);
            }
            else
            {
                return Damage;
            }
        }
        public void DeBuffStackDestroy(BattleChar buffMaster, Buff buff)
        {
            //if (buffMaster.Info.Ally != this.BChar.Info.Ally)
            //{
                Damage_count += 5;
            //}
        }
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            Buff MainBuff = BuffTaker.BuffReturn(addedbuff.BuffData.Key);
            if (MainBuff != null && MainBuff.BuffData.Debuff && MainBuff.StackNum >= MainBuff.BuffData.MaxStack)
            {
                Damage_count += 5;
            }
        }
        public int Damage_count = 5;
    }
}