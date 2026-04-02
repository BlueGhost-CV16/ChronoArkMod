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
	/// 勇气
	/// </summary>
    public class B_Cirno_Explorer_0:Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.MaxHP = 3 * this.StackNum;
            this.PlusStat.def = 3 * this.StackNum;
            this.PlusStat.HEALTaken = 3f * this.StackNum;
            this.PlusStat.crihit = -3 * this.StackNum;
            this.PlusStat.AggroPer = 20 * this.StackNum;
        }
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusPerStat.MaxHP = 3 * this.StackNum;
            this.PlusStat.def = 3 * this.StackNum;
            this.PlusStat.HEALTaken = 3f * this.StackNum;
            this.PlusStat.crihit = -3 * this.StackNum;
            this.PlusStat.AggroPer = 20 * this.StackNum;
        }
    }
}