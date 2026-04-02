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
	/// 冻伤
	/// 自身被施加超过层数上限的冻伤时，立即对自身施加1层冻结。如果成功施加冻结，解除自身的冻伤。
	/// </summary>
    public class B_Cirno_0:Buff, IP_BuffAdd
    {
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            if (BuffTaker == this.BChar && base.StackNum >= this.BuffData.MaxStack && (addedbuff.BuffData.Key == "B_Cirno_0" || addedbuff.BuffData.Key == "B_Daiyousei_Blue_T_0") && !BuffTaker.GetStat.Stun)
            {
                if (this.BChar.BuffAdd("B_Cirno_T_1", Usestate_L) != null)
                {
                    this.SelfDestroy();
                    //BattleSystem.DelayInputAfter(ColdSelfDestroy());
                }
            }
        }
        public override void Init()
        {
            base.Init();
            this.PlusStat.spd = -1 * StackNum / 2;
            this.PlusStat.crihit = 9 * StackNum / 2;
            this.PlusStat.hit = -9f * StackNum / 2;
            this.PlusStat.dod = -9f * StackNum / 2;
            this.PlusStat.def = -9f * StackNum / 2;
        }
        public IEnumerator ColdSelfDestroy()
        {
            yield return null;
            this.SelfDestroy();
        }
    }
}