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
	/// 符卡能量
	/// 叠加到4层时，解除此buff并获得1层符卡层数。
	/// </summary>
    public class B_Youmu_P_0:Buff
    {
        //public override void Init()
        //{
        //    base.Init();
        //    this.OnePassive = true;
        //    if (this.StackNum == 4)
        //    {
        //        this.BChar.BuffAdd("B_Youmu_P", this.BChar);
        //    }
        //    if (this.StackNum >= 4)
        //    {
        //        this.SelfDestroy();
        //    }
        //}
    }
}