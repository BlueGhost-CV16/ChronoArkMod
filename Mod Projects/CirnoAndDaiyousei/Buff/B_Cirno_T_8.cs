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
	/// 过冷
	/// </summary>
    public class B_Cirno_T_8:Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Damage = -30;
            this.PlusStat.DMGTaken = 30f;
            this.PlusStat.crihit = 30;
            this.PlusStat.dod = -30f;
        }
    }
}