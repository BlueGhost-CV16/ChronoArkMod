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
	/// 无限的生命之泉
	/// 回合开始时，恢复25%最大生命值。
	/// </summary>
    public class B_Kaguya_S_4_0:Buff, IP_PlayerTurn
    {
		public void Turn()
		{
			this.BChar.Heal(this.BChar, (float)(this.BChar.Info.get_stat.maxhp * 0.20), false, false, null);
        }
    }
}