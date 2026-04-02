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
    /// 白楼剑
    /// </summary>
    public class B_Youmu_Hakurouken_T : Buff, IP_DamageChange_Hit_sumoperation
    {
        public void DamageChange_Hit_sumoperation(Skill SkillD, int Damage, ref bool Cri, bool View, ref int PlusDamage)
        {
            if (this.StackInfo.Find((StackBuff buff) => buff.UseState == SkillD.Master) != null && SkillD.IsDamage)
            {
                PlusDamage = 3 * this.StackInfo.FindAll((StackBuff buff) => buff.UseState == SkillD.Master).Count;
            }
        }
    }
}