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
	/// 「燃烧殆尽吧！」
	/// 每回合结束时，对所有敌人施加3次烧伤痛苦减益，每次1层。
	/// 每次敌人被施加超过层数上限的烧伤时，立刻造成1次相当于10层烧伤痛苦减益的痛苦伤害。
	/// </summary>
    public class B_Mokou_S_R_1 : Buff, IP_TurnEndButtonEnemy, IP_BuffAdd
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void TurnEndButtonEnemy()
        {
            foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
            {
                battleChar.BuffAdd("B_Mokou_T_1", this.BChar, false, 0, false, -1, false);
                battleChar.BuffAdd("B_Mokou_T_1", this.BChar, false, 0, false, -1, false);
                battleChar.BuffAdd("B_Mokou_T_1", this.BChar, false, 0, false, -1, false);
            }
        }
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            Debug.Log(BuffUser);
            Debug.Log(BuffTaker);
            Debug.Log(addedbuff.BuffData.Key);
            Debug.Log(addedbuff.StackNum);
            if (BuffTaker != this.BChar && BuffUser == this.BChar && addedbuff.BuffData.Key == "B_Mokou_T_1"
              && BuffTaker?.BuffReturn(addedbuff.BuffData.Key)?.StackNum == addedbuff.BuffData.MaxStack)
            {
                int dmg = addedbuff.DotDMGView();
                int num = addedbuff.BuffData.MaxStack;
                //int num1 = dmg / num;
                BuffTaker.Damage(BuffUser, dmg * num / 2, false, true);
            }
        }
    }
}