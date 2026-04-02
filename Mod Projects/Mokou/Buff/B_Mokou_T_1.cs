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
namespace Mokou
{
	/// <summary>
	/// 烧伤
	/// </summary>
    public class B_Mokou_T_1:Buff
    {
        public override void Init()
        {
            base.Init();
            if (this.BChar.BuffFind("B_Mokou_S_R_EX"))
            {
                this.PlusPerStat.Damage = (2 * base.StackNum);
            }
            else
            {
                this.PlusPerStat.Damage = (-2 * base.StackNum);
            }
        }
        public override void BuffStat()
        {
            base.BuffStat();
            if (this.BChar.BuffFind("B_Mokou_S_R_EX"))
            {
                this.PlusPerStat.Damage = (2 * base.StackNum);
            }
            else
            {
                this.PlusPerStat.Damage = (-2 * base.StackNum);
            }
        }
    }
}