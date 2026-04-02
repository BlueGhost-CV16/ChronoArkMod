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
	/// 妖精们的守护者
	/// 本场战斗内，大妖精的被动还会在受到伤害时生效。
	/// </summary>
    public class B_Daiyousei_S_R_2_0:Buff
    {
        public override void Init()
        {
            base.Init();
            if (BattleSystem.instance != null && BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Daiyousei_EX());
            }
            if (BattleSystem.instance != null)
            {
                BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().B_Daiyousei_S_R_2 = true;
            }
        }
    }
}