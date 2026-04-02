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
namespace Koakuma
{
    /// <summary>
    /// 翡翠的排挤原理
    /// 保护体力极限。
    /// </summary>
    public class B_Koakuma_Boss_P_0 : Buff
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusStat.Strength = true;
            this.PlusStat.DMGTaken = 10f;
            this.PlusStat.HEALTaken = 30f;
        }
    }
}