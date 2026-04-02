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
	/// -彷徨的灵魂-
	/// 本回合内生命值不会低于50。
	/// </summary>
    public class B_Yuyuko_S_0:Buff, IP_HPChange, IP_TurnEnd, IP_DamageTakeChange_sumoperation
    {
        public void DamageTakeChange_sumoperation(BattleChar Hit, BattleChar User, int Dmg, bool Cri, ref int PlusDmg, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (Dmg >= Hit.Info.get_stat.maxhp - 20)
            {
                PlusDmg = Hit.Info.get_stat.maxhp - 20 - Dmg;
            }
        }
        public void HPChange(BattleChar Char, bool Healed)
        {
            if (this.BChar.HP < 20)
            {
                //Debug.Log("-彷徨的灵魂-");
                this.BChar.HP = 20;
                this.PlusStat.invincibility = true;
            }
            else
            {
                this.PlusStat.invincibility = false;
            }
        }
        public void TurnEnd()
        {
            this.SelfDestroy();
        }
    }
}