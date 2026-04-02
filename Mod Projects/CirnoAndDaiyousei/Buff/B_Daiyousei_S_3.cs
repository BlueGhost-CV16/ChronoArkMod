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
	/// 新叶生长
	/// </summary>
    public class B_Daiyousei_S_3:Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.hit = 20f;
            this.PlusStat.dod = 10f;
        }
    }
}