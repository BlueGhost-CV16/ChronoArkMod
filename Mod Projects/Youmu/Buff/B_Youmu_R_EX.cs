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
	/// <color=#red>「流 刃 似 火」</color>
	/// 每次对敌人造成非痛苦伤害时，额外施加一层<color=purple>烧伤痛苦减益</color>并立刻结算一次<color=purple>烧伤痛苦减益</color>。这次<color=purple>烧伤</color>只会造成三分之一的伤害。
	/// </summary>
    public class B_Youmu_R_EX:Buff, IP_DealDamage
    {
        public void DealDamage(BattleChar battleChar, int dmg, bool cri, bool dot)
        {
            if (ModManager.getModInfo("Mokou") != null && !dot && !BattleSystem.instance.AllyTeam.AliveChars.Contains(battleChar))
            {
                battleChar.BuffAdd("B_Mokou_T_1", this.BChar);
                if (battleChar.BuffFind("B_Mokou_T_1"))
                {
                    Buff buff = battleChar.BuffReturn("B_Mokou_T_1");
                    int Dmg = buff.Tick();
                    int num = buff.StackNum;
                    int num1 = Dmg / num;
                    new WaitForSecondsRealtime(0.1f);
                    battleChar.Damage(this.BChar, num * num1 / 3, false, true, true, 0, false, false, false);
                }
            }
        }
    }
}