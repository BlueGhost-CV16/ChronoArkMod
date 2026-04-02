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
	/// 散星
	/// 叠加到3层时对自身施加[散气]减益。
	/// </summary>
    public class B_HoanMeirin_Knife:Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.hit = -8f * this.StackNum;
            this.PlusStat.dod = -8f * this.StackNum;
            if (BattleSystem.instance != null && this.StackNum == this.BuffData.MaxStack && !this.BChar.BuffFind("B_HoanMeirin_Knife_0"))
            {
                this.BChar.BuffAdd("B_HoanMeirin_Knife_0", this.Usestate_L);
            }
        }
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusStat.hit = -8f * this.StackNum;
            this.PlusStat.dod = -8f * this.StackNum;
        }
    }
}