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
	/// 野花绽放
	/// </summary>
    public class B_Daiyousei_S_4:Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.HEALTaken = 20f * this.StackNum;
        }
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusStat.HEALTaken = 20f * this.StackNum;
        }
    }
}