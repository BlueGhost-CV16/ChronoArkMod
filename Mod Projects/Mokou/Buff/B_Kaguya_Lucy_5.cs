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
	/// 神宝「蓬莱的玉枝　-梦色之乡-」
	/// 将一张「永夜归返」加入手牌。
	/// 完成了难题难题「蓬莱的弹枝　-七色的弹幕-」获得的奖励。
	/// </summary>
    public class B_Kaguya_Lucy_5:Buff, IP_SkillUseHand_Team
    {
        public void SKillUseHand_Team(Skill skill)
        {
            if (!skill.Master.IsLucyNoC)
            {
                skill.Master.Heal(skill.Master, 4, false, false, new BattleChar.ChineHeal());
            }
        }
    }
}