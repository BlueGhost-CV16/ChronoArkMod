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
    public class B_Kaguya_Lucy_HP:Buff
    {
        public override void Init()
        {
            base.Init();
            if (BattleSystem.instance.EnemyTeam.AliveChars.Find((BattleChar a) => a.Info.KeyData == "Kaguya").BuffFind("B_Kaguya_Lunatic"))
            {
                PlusPerStat.MaxHP = 20;
            }
            else
            {
                PlusPerStat.MaxHP = 50;
            }
        }
        public override void BuffStat()
        {
            base.BuffStat();
            if (BattleSystem.instance.EnemyTeam.AliveChars.Find((BattleChar a) => a.Info.KeyData == "Kaguya").BuffFind("B_Kaguya_Lunatic"))
            {
                PlusPerStat.MaxHP = 20;
            }
            else
            {
                PlusPerStat.MaxHP = 50;
            }
        }
    }
}