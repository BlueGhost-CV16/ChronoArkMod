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
	/// 华灵「Butterfly Delusion」
	/// 每回合开始时，恢复25%最大体力值。
	/// </summary>
    public class B_Yuyuko_S_1:Buff, IP_PlayerTurn
    {
        public int Turn_Count = 4;
        public override string DescExtended()
        {
                return base.DescExtended().Replace("&a", Turn_Count.ToString());
        }
        public void Turn()
        {
            BattleSystem.DelayInputAfter(EX_ability_Youmu.CreateNewGhost());
            this.BChar.Heal(this.BChar, (float)(this.BChar.Info.get_stat.maxhp * 0.15), false, false, null);
            this.Turn_Count--;
            if (this.Turn_Count == 0)
            {
                this.SelfDestroy();
            }
        }
    }
}