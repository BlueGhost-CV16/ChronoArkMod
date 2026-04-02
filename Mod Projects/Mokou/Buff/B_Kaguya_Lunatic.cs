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
	/// Lunatic
	/// 每个阶段出现额外的弹幕攻击
	/// </summary>
    public class B_Kaguya_Lunatic:Buff
    {
        public override void BuffStat()
        {
            this.PlusPerStat.Damage = 15;
            this.PlusStat.maxhp = 100;
            this.PlusStat.hit = 8f;
            this.PlusStat.def = 8f;
            this.PlusStat.dod = 8f;
            base.BuffStat();
        }
    }
}