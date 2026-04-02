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
namespace Koakuma
{
    /// <summary>
    /// 魔力烧灼
    /// 每次行动后，使&a获得1点<color=#ED8B9A>魔力</color>。
    /// </summary>
    public class B_Koakuma_Knight_P_FakeMagic_1_2 : Buff, IP_Magic_Change
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", BattleSystem.instance != null ? this.Usestate_L.Info.Name.ToString() : this.BChar.Info.Name);
        }
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusStat.def = (float)(-1.5 * this.Usestate_L.MagicPower_Count());
            this.PlusStat.hit = (float)(-1.5 * this.Usestate_L.MagicPower_Count());
        }
        public void MagicChange(Buff MainBuff, int ChangeNum)
        {
            this.BuffStat();
        }
    }
}