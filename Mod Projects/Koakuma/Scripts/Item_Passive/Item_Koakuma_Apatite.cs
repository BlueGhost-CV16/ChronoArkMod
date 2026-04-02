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
namespace Koakuma
{
    /// <summary>
    /// 红宝石
    /// 每回合开始时，获得1次交换次数。
    /// </summary>
    public class Item_Koakuma_Apatite : PassiveItemBase, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void Turn()
        {
            BattleSystem.instance.AllyTeam.DiscardCount++;
            BattleSystem.instance.AllyTeam.WaitCount++;
        }
        //public void EnableItem()
        //{
        //    base.IncreaseArkPassiveNum(1);
        //}
    }
}