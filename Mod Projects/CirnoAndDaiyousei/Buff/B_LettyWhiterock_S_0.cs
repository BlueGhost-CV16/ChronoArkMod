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
	/// 残阳
	/// 无效自身的[寒气]减益造成的属性值降低。
	/// </summary>
    public class B_LettyWhiterock_S_0:Buff
    {
        public override void Init()
        {
            base.Init();
            //if (this.BChar.BuffFind("B_LettyWhiterock_T_0"))
            //{
            //    this.BChar.BuffReturn("B_LettyWhiterock_T_0").BuffStat();
            //}
        }
    }
}