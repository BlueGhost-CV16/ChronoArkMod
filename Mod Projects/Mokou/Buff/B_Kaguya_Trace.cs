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
	/// 自机狙目标
	/// </summary>
    public class B_Kaguya_Trace:Buff, IP_SkillUseHand_Team
    {
        public void SKillUseHand_Team(Skill skill)
        {
            if (BattleSystem.instance.AllyTeam.AliveChars.Find((BattleChar a) => a == skill.Master) != null && !skill.Master.IsLucyNoC)
            {
                //Debug.Log("自机狙目标转换");
                this.TagetChar = BattleSystem.instance.AllyTeam.AliveChars.Find((BattleChar a) => a == skill.Master);
                if (skill.IsDamage)
                {
                    //Debug.Log("使用的是攻击技能");
                    Skill_isHeal = false;
                }
                else
                {
                    //Debug.Log("使用的不是攻击技能");
                    Skill_isHeal = true;
                }
            }
        }
        public BattleChar TagetChar;    
        public bool Skill_isHeal = false;
    }
}