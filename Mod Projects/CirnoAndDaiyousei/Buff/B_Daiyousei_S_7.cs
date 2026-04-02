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
    /// 粼粼波光
    /// 如果自身拥有“大酱的照料”，获得体力极限保护。
    /// </summary>
    public class B_Daiyousei_S_7 : Buff
    {
        public override void Init()
        {
            base.Init();
        }
        private int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            Fixed_count++;
            if (Fixed_count > 20)
            {
                if (this.BChar.BuffFind("B_Daiyousei_0"))
                {
                    this.PlusStat.Strength = true;
                }
                else
                {
                    this.PlusStat.Strength = false;
                }
            }
        }
    }
}