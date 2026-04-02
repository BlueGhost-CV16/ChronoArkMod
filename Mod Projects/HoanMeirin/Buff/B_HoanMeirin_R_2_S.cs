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
	/// 以柔克刚
	/// </summary>
    public class B_HoanMeirin_R_2_S:Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.cri = 8f * this.StackNum;
            this.PlusStat.PlusCriDmg = 8f * this.StackNum;
        }
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusStat.cri = 8f * this.StackNum;
            this.PlusStat.PlusCriDmg = 8f * this.StackNum;
        }
    }
}