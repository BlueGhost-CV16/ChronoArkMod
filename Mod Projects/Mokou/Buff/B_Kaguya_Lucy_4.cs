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
	/// 神宝「无限的生命之泉」
	/// 完成了难题「燕的子安贝　-永命线-」获得的奖励。
	/// </summary>
    public class B_Kaguya_Lucy_4:Buff
    {
        public override void Init()
        {
            foreach (BattleChar b in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (b.BuffFind("B_Kaguya_S_Achieve", false) == false)
                {
                    b.BuffAdd("B_Kaguya_S_Achieve", b);
                }
            }
        }
    }
}