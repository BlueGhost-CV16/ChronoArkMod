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
    /// 恶魂
    /// 本回合内，每次发动“半灵撞击”时，获得一次交换机会。
    /// </summary>
    public class B_Youmu_Ex_LucyD_1 : Buff/*, IP_SkillUse_Team*/, IP_SkillUseHand_Team
    {
        public void SKillUseHand_Team(Skill skill)
        {
            if (skill.MySkill.KeyID == "S_Youmu_Ex_0")
            {
                BattleSystem.instance.AllyTeam.DiscardCount += 1;
            }
        }
        //public void SkillUseTeam(Skill skill)
        //{
        //    if (skill.MySkill.KeyID == "S_Youmu_P")
        //    {
        //        BattleSystem.instance.AllyTeam.DiscardCount += 1;
        //    }
        //}
    }
}