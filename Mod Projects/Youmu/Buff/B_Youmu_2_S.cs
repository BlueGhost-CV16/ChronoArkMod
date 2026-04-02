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
	/// 聚精会神
	/// 生成拔刀斩时，解除1层该增益，并使生成的拔刀斩获得费用-1。
	/// </summary>
    public class B_Youmu_2_S:Buff
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusStat.hit = 5f * base.StackNum;
            this.PlusStat.cri = 5f * base.StackNum;
        }
    }
}