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
namespace HoanMeirin
{
	/// <summary>
	/// 霸体
	/// </summary>
    public class B_HoanMeirin_R_2_0_S : Buff
    {
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusStat.DMGTaken = -20f;
            this.PlusStat.Strength = true;
            this.PlusStat.RES_DOT = 50f;
            this.PlusStat.RES_CC = 50f;
            this.PlusStat.RES_DEBUFF = 50f;
            this.PlusStat.DeadImmune = 50;
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (base.Usestate_L.IsDead)
            {
                base.SelfDestroy(false);
            }
        }
    }
}