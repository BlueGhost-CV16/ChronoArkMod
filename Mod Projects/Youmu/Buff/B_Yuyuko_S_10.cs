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
	/// 伤害统计
	/// </summary>
    public class B_Yuyuko_S_10:Buff, IP_DamageTake
    {
        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        {
            this.damageTaken += Dmg;
            if (this.damageTaken >= this.BChar.Info.get_stat.maxhp * 0.2)
            {
                foreach (CastingSkill item in BattleSystem.instance.EnemyCastSkills)
                {
                    if (item.skill.MySkill.KeyID == "S_Yuyuko_10")
                    {
                        BattleSystem.instance.ActWindow.CastingWaste(item);
                        BattleSystem.instance.EnemyCastSkills.Remove(item);
                        //BattleSystem.instance.EnemyCastSkills.RemoveAll((CastingSkill a) => a.skill.MySkill.KeyID == item.skill.MySkill.KeyID);
                        break;
                    }
                }
                this.SelfDestroy();
                //this.BChar.BuffReturn(ModItemKeys.Buff_Diana_P_2, false).StackInfo[0].RemainTime--;
            }
        }
        public int damageTaken = 0;
    }
}