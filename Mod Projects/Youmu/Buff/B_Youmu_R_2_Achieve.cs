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
    /// 格挡成功
    /// 下回合开始时，将炯眼剑加入手中。
    /// </summary>
    public class B_Youmu_R_2_Achieve : Buff, IP_PlayerTurn
    {
        public void Turn()
        {
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills_Deck)
            {
                if (skill.MySkill.KeyID == "S_Youmu_R_2" || skill.MySkill.KeyID == "S_Youmu_Ex_R_2")
                {
                    BattleSystem.instance.AllyTeam.ForceDraw(skill);
                }
            }
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills_UsedDeck)
            {
                if (skill.MySkill.KeyID == "S_Youmu_R_2" || skill.MySkill.KeyID == "S_Youmu_Ex_R_2")
                {
                    BattleSystem.instance.AllyTeam.ForceDraw(skill);
                }
            }
            this.SelfDestroy();
        }
    }
}