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
	/// 妖精之家
	/// 和特殊精英怪们战斗。
	/// 胜利时获得特别奖励。
	/// [确定奖励：钥匙]
	/// Button
	/// 靠近一点看看……
	/// ButtonToolTip
	/// 与大妖精们战斗！
	/// </summary>
    public class RE_DaiyouseiHouse : RandomEventBaseScript
    {
        public override void UseButton1()
        {
            FieldSystem.instance.BattleStart(new GDEEnemyQueueData("Queue_Daiyousei"),
              GDEItemKeys.BattleMaps_BattleMap_Beach, false, false, "", "", false);
            base.ChangeDesc(base.Orderstrings[0], true);
            base.EventDisable();
        }
    }
}