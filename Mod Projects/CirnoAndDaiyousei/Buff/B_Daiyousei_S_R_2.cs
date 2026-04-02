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
	/// 妖精大战争！
	/// </summary>
    public class B_Daiyousei_S_R_2:Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.MaxHP = 15;
            this.PlusPerStat.Damage = 15;
            this.PlusPerStat.Heal = 15;
            this.PlusStat.def = 15f;
            this.PlusStat.cri = 15f;
            this.PlusStat.dod = 15f;
            this.PlusStat.hit = 15f;
            this.PlusStat.HIT_CC = 15f;
            this.PlusStat.HIT_DEBUFF = 15f;
            this.PlusStat.HIT_DOT = 15f;
            this.PlusStat.RES_CC = 15f;
            this.PlusStat.RES_DEBUFF = 15f;
            this.PlusStat.RES_DOT = 15f;
        }
    }
}