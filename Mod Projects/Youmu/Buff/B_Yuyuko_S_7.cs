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
using NLog.Targets;
namespace Youmu
{
	/// <summary>
	/// 生者必灭之理 -魔境-
	/// 每个玩家回合开始时，对全体目标造成相当于各个目标最大生命值15%的痛苦伤害（最低5点）。
	/// 剩余回合：&a
	/// </summary>
    public class B_Yuyuko_S_7:Buff, IP_PlayerTurn
    {
        public int Turn_Count = 4;
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", Turn_Count.ToString());
        }
        public void Turn()
        {
            BattleSystem.DelayInputAfter(EX_ability_Youmu.CreateNewGhost());
            foreach (BattleChar battleChar in BattleSystem.instance.EnemyList)
            {
                if (battleChar != this.BChar)
                {
                    BattleSystem.DelayInput(this.Damage(battleChar));
                }
            }
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                BattleSystem.DelayInput(this.Damage(battleChar));
            }
            this.Turn_Count--;
            if (this.Turn_Count == 0)
            {
                this.SelfDestroy();
            }
        }
        public IEnumerator Damage(BattleChar battleChar)
        {
            int dmg = (int)(battleChar.Info.get_stat.maxhp * 0.1);
            if (dmg < 3)
            {
                dmg = 3;
            }
            if (battleChar.HP > 0)
            {
                battleChar.Damage(this.BChar, dmg, false, Pain: true, NOEFFECT: true);
            }
            yield break;
        }
    }
}