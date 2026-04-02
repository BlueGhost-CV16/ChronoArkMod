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
	/// 难题完成
	/// 成功完成了辉夜的难题，全体友方获得增益。
	/// </summary>
    public class B_Kaguya_S_Achieve:Buff
    {
        public override void Init()
        {
            this.PlusPerStat.Damage = 10;
            this.PlusPerStat.Heal = 10;
            this.PlusStat.maxhp = 8;
            this.PlusStat.hit = 10;
            this.PlusStat.dod = 10f;
            this.PlusStat.cri = 10;
            this.PlusStat.RES_CC = 10;
            this.PlusStat.RES_DEBUFF = 10;
            this.PlusStat.RES_DOT = 10;
            this.PlusStat.HIT_CC = 10;
            this.PlusStat.HIT_DEBUFF = 10;
            this.PlusStat.HIT_DOT = 10;
        }
    }
}