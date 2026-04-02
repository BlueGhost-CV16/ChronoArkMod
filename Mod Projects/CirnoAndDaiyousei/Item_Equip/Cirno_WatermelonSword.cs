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
	/// 西瓜刀
	/// </summary>
    public class Cirno_WatermelonSword:EquipBase
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.atk = 1f;
            this.PlusStat.def = 5f;
            this.PlusPerStat.MaxHP = 15;
            //this.PlusStat.maxhp = 15;
        }
    }
}