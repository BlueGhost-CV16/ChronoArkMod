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
    /// <color=#red>「火 似 刃 流」</color>
    /// 受到的痛苦伤害减半。
    /// <color=purple>烧伤痛苦减益</color>的攻击力下降效果变为攻击力上升。
    /// </summary>
    public class B_Mokou_S_R_EX : Buff, IP_DamageTakeChange
    {
        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (NODEF)
            {
                return Dmg / 2;
            }
            else
            {
                return Dmg;
            }
        }
    }
}