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
	/// 神宝「火蜥蜴之盾」
	/// </summary>
    public class B_Kaguya_Lucy_DEF:Buff, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            if (BattleSystem.instance.EnemyTeam.AliveChars.Find((BattleChar a) => a.Info.KeyData == "Kaguya").BuffFind("B_Kaguya_Lunatic"))
            {
                PlusStat.DMGTaken = -10f;
            }
            else
            {
                PlusStat.DMGTaken = -40f;
            }
            PlusStat.Strength = true;
        }
        public override void BuffStat()
        {
            base.BuffStat();
            if (BattleSystem.instance.EnemyTeam.AliveChars.Find((BattleChar a) => a.Info.KeyData == "Kaguya").BuffFind("B_Kaguya_Lunatic"))
            {
                PlusStat.DMGTaken = -10f;
            }
            else
            {
                PlusStat.DMGTaken = -40f;
            }
            PlusStat.Strength = true;
        }
        public void Turn()
        {
            this.SelfDestroy();
        }
    }
}