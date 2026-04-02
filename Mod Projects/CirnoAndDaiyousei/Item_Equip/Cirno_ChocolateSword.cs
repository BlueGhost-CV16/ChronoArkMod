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
	/// 巧克力剑
	/// 在篝火处与稀有及以上品质的装备合成时升级为中奖剑。
	/// <color=#919191>正义使者手持的巧克力长刀，拿在手里瞬间感觉燃起来了！</color>
	/// </summary>
    public class Cirno_ChocolateSword:EquipBase
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.atk = 2f;
            this.PlusStat.def = 13f;
            this.PlusPerStat.MaxHP = 18;
            //this.PlusStat.maxhp = 20;
            this.PlusStat.AggroPer = 33;
        }
    }
}