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
    /// 魔力烧灼
    /// 每次行动后，使&a获得1点<color=#ED8B9A>魔力</color>。
    /// </summary>
    public class B_Koakuma_Knight_P_FakeMagic_5_0 : Buff
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusStat.def = 15f;
            this.PlusStat.Strength = true;
        }
    }
}