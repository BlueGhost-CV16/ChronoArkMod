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
	/// 神宝「火蜥蜴之盾」
	/// 全队受到的伤害减少2点，如果伤害减到0以下，视为0点伤害。
	/// 完成了难题「佛御石之钵　-不碎的意志-」获得的奖励。
	/// </summary>
    public class B_Kaguya_Lucy_3:Buff, IP_DamageTakeChange
    {
        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false,
          bool NOEFFECT = false, bool Preview = false)
        {
            if (Hit.MyTeam == BattleSystem.instance.AllyTeam)
            {
                if (Dmg >= 2)
                {
                    return Dmg - 2;
                }
                else
                {
                    return 0;
                }
                
            }
            else
            {
                return Dmg;
            }
        }
    }
}