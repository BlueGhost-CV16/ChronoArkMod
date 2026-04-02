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
	/// Lunatic难度
	/// </summary>
    public class B_Yuyuko_Lunatic:Buff
    {
        public override void BuffStat()
        {
            this.PlusPerStat.Damage = 15;
            this.PlusStat.maxhp = 50;
            this.PlusStat.hit = 10f;
            this.PlusStat.def = 5f;
            this.PlusStat.dod = 5f;
            base.BuffStat();
        }
    }
}