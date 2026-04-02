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
namespace Youmu
{
    /// <summary>
    /// 受伤统计
    /// </summary>
    public class B_Youmu_P_T : Buff, IP_DamageChange_Hit_sumoperation//, IP_DamageTake
    {
        private readonly List<string> SC = new List<string>()
        {
            "S_Youmu_P_0",
            "S_Youmu_5", "S_Youmu_6",
            //"S_Youmu_Ex_10_0",
            "S_Youmu_Ex_2",
            "S_Youmu_Ex_3", "S_Youmu_Ex_5",
            "S_Youmu_Ex_7", "S_Youmu_Ex_9",
            "S_Youmu_Ex_R_2", "S_Youmu_Ex_R_3",
            "S_Youmu_Ex_R_2_0", "S_Youmu_Ex_R_2_1",
            "S_Youmu_Ex_R_3_0", "S_Youmu_Ex_R_3_1",
            "S_Youmu_Ex_R_3_2"
        };
        public override void Init()
        {
            base.Init();
        }
        public void DamageChange_Hit_sumoperation(Skill SkillD, int Damage, ref bool Cri, bool View, ref int PlusDamage)
        {
            if (Damage > 0 && SkillD.Master == this.Usestate_L && !SC.Contains(SkillD.MySkill.KeyID) && !View)
            {
                if (this.Usestate_F.BuffFind("B_Youmu_P"))
                {
                    (this.Usestate_F.BuffReturn("B_Youmu_P") as B_Youmu_P).Spell_Energy_Change(1);
                }
            }
        }
        //public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        //{
        //    if (User.Info.KeyData == "Youmu" && Dmg > 0 && !NODEF && !User.BuffFind("B_Youmu_SC"))
        //    {
        //        if (User.BuffFind("B_Youmu_P") && User.BuffReturn("B_Youmu_P").StackNum == 5)
        //        {
        //            return;
        //        }
        //        else
        //        {
        //            User.BuffAdd("B_Youmu_P_0", User);
        //        }
        //    }
        //}
    }
}