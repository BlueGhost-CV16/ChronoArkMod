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
namespace AkiSister
{
	/// <summary>
	/// 凋零
	/// </summary>
    public class B_AkiSizuha_P_T : Buff
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusStat.RES_DOT = this.StackNum > this.BuffData.MaxStack ? -4f * this.BuffData.MaxStack + (this.StackNum - this.BuffData.MaxStack) * -4f / 2 : -4f * this.StackNum;
        }
    }
}