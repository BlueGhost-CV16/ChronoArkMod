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
namespace Youmu
{
    public class B_Yuyuko_Fan:Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.MaxHP = -2 * this.StackNum;
        }
    }
}