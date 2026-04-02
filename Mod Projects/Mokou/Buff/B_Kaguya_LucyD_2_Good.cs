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
	/// 难题完成
	/// 下个回合开始时，抽取1个技能，恢复1点法力值。
	/// </summary>
    public class B_Kaguya_LucyD_2_Good:Buff, IP_PlayerTurn
    {
        public void Turn()
        {
            BattleSystem.instance.AllyTeam.Draw(1);
            BattleSystem.instance.AllyTeam.AP += 1;
            base.SelfDestroy(false);
        }
    }
}