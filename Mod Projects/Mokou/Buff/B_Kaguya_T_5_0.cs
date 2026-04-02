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
	/// 符卡封位
	/// </summary>
    public class B_Kaguya_T_5_0:Buff
    {
        public override void BuffStat()
        {
            this.PlusStat.dod = (float)(-8 * base.StackNum);
        }
    }
}