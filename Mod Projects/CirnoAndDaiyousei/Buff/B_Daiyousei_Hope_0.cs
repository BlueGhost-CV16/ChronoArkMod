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
	/// 希望
	/// </summary>
    public class B_Daiyousei_Hope_0:Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Damage = 3 * this.StackNum;
            this.PlusPerStat.Heal = 3 * this.StackNum;
            this.PlusStat.cri = 3f * this.StackNum;
            this.PlusStat.dod = 3f * this.StackNum;
            this.PlusStat.hit = 3f * this.StackNum;
        }
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusPerStat.Damage = 3 * this.StackNum;
            this.PlusPerStat.Heal = 3 * this.StackNum;
            this.PlusStat.cri = 3f * this.StackNum;
            this.PlusStat.dod = 3f * this.StackNum;
            this.PlusStat.hit = 3f * this.StackNum;
        }
    }
}