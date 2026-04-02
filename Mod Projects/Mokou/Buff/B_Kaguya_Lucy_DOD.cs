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
	/// </summary>
    public class B_Kaguya_Lucy_DOD:Buff
    {
        public override void Init()
        {
            base.Init();
            if (BattleSystem.instance.EnemyTeam.AliveChars.Find((BattleChar a) => a.Info.KeyData == "Kaguya").BuffFind("B_Kaguya_Lunatic"))
            {
                PlusStat.dod = 10f;
                this.BarrierHP = 10;
            }
            else
            {
                PlusStat.dod = 30f;
                this.BarrierHP = 20;
            }
        }
        public override void BuffStat()
        {
            base.BuffStat();
            if (BattleSystem.instance.EnemyTeam.AliveChars.Find((BattleChar a) => a.Info.KeyData == "Kaguya").BuffFind("B_Kaguya_Lunatic"))
            {
                PlusStat.dod = 10f;
                this.BarrierHP = 10;
            }
            else
            {
                PlusStat.dod = 30f;
                this.BarrierHP = 20;
            }
        }
    }
}