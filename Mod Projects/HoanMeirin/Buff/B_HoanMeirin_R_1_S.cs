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
    /// 猛虎内劲
    /// 每回合开始时，获得1层虎劲。
    /// </summary>
    public class B_HoanMeirin_R_1_S : Buff, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.PlusCriDmg = 40f;
        }
        public void Turn()
        {
            this.BChar.BuffAdd("B_HoanMeirin_0_S", this.BChar);
        }
    }
}