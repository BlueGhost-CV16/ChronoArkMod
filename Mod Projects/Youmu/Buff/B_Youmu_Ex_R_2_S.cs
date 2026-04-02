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
	/// <summary>
	/// 空观剑「六根清净斩」
	/// </summary>
    public class B_Youmu_Ex_R_2_S:Buff, IP_PlayerTurn
    {
        public void Turn()
        {
            this.SelfDestroy();
        }
    }
}