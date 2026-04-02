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
	/// 神宝「耀眼的龙玉」
	/// 每回合结束时，超额治疗所有友方4点体力值。
	/// 完成了难题「龙颈之玉　-五色的弹丸-」获得的奖励。
	/// </summary>
    public class B_Kaguya_Lucy_1:Buff, IP_TurnEnd
    {
		public void TurnEnd()
		{
            foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
            {
                battleAlly.Heal(battleAlly, 6, false, true, null);
            }
        }
    }
}