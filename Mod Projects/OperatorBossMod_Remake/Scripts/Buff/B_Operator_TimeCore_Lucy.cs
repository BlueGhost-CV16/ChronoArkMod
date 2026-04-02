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
namespace OperatorBossMod_Remake
{
	/// <summary>
	/// 增加最大法力值
	/// </summary>
    public class B_Operator_TimeCore_Lucy : Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.MPR = base.StackNum;
        }
    }
}