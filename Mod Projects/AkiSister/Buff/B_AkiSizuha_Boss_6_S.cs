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
	/// 「金色传说」
	/// </summary>
    public class B_AkiSizuha_Boss_6_S : Buff
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusPerStat.Damage = 10 * base.StackNum;
            this.PlusPerStat.Heal = 10 * base.StackNum;
            this.PlusStat.hit = 10f * base.StackNum;
            this.PlusStat.dod = 10f * base.StackNum;
            this.PlusStat.HIT_CC = 10f * base.StackNum;
            this.PlusStat.HIT_DEBUFF = 10f * base.StackNum;
            this.PlusStat.HIT_DOT = 10f * base.StackNum;
            this.PlusStat.RES_CC = 10f * base.StackNum;
            this.PlusStat.RES_DEBUFF = 10f * base.StackNum;
            this.PlusStat.RES_DOT = 10f * base.StackNum;
        }
    }
}