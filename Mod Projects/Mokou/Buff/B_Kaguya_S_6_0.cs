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
	/// 操控永远的力量
	/// 被困于永远之中吧！——蓬莱山辉夜
	/// </summary>
    public class B_Kaguya_S_6_0:Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.Stun = true;
            this.NoShowTimeNum_Tooltip = true;
        }
    }
}