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
namespace HoanMeirin
{
	/// <summary>
	/// 震星
	/// </summary>
    public class B_HoanMeirin_10_T:Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.hit = -6f * this.StackNum;
        }
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusStat.hit = -6f * this.StackNum;
        }
    }
}