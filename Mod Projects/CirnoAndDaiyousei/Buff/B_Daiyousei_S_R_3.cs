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
namespace CirnoAndDaiyousei
{
    /// <summary>
    /// 「无名的妖精公主」
    /// 自身的所有治疗量固定增加2点。
    /// 每回合开始时，给予所有友军1层“大酱的照料”。
    /// </summary>
    public class B_Daiyousei_S_R_3 : Buff, IP_Heal_User, IP_PlayerTurn
    {
        public int Heal_User(BattleChar Target, int HealNum)
        {
            if (!Target.Dummy && !Target.IsDead)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
        public void Turn()
        {
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                battleChar.BuffAdd("B_Daiyousei_0", this.BChar);
            }
        }
        //public void TurnEnd()
        //{
        //    
        //}
    }
}