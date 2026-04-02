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
	/// 神宝「佛体的金刚石」
	/// 每回合开始时，额外抽一张牌。
	/// 完成了难题「佛御石之钵　-不碎的意志-」获得的奖励。
	/// </summary>
    public class B_Kaguya_Lucy_2: Buff, IP_PlayerTurn
    {
        public void Turn()
        {
            //BattleSystem.instance.AllyTeam.Draw(1);
            BattleSystem.instance.AllyTeam.AP += 1;
        }
    }
}