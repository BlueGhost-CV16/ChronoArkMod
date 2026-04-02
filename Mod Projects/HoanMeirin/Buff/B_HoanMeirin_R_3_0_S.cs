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
namespace HoanMeirin
{
    /// <summary>
    /// 无敌
    /// 受到伤害变为0。
    /// </summary>
    public class B_HoanMeirin_R_3_0_S : Buff, IP_DamageTakeChange
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.Strength = true;
        }
        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (Hit == this.BChar)
            {
                return 0;
            }
            else
            {
                return Dmg;
            }
        }
    }
}