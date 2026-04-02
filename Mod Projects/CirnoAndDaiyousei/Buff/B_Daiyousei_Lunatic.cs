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
	/// 愤怒的妖精们！
	/// </summary>
    public class B_Daiyousei_Lunatic:Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.MaxHP = 30;
            this.PlusPerStat.Damage = 15;
            this.PlusStat.RES_CC = 10f;
            this.PlusStat.RES_DEBUFF = 10f;
            this.PlusStat.RES_DOT = 10f;
        }
    }
}