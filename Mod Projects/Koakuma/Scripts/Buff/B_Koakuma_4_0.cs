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
	/// 绯红的月夜
	/// 施加减益时，有&a%（&user的治疗力的2倍）的概率额外施加1层。
	/// </summary>
    public class B_Koakuma_4_0 : Buff, IP_BuffAdd
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusStat.Strength = true;
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", ((int)(2 * this.Usestate_F.GetStat.reg)).ToString()).Replace("&user", this.Usestate_F.Info.Name.ToString());
        }
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            if (this.IsBuffAdding)
            {
                return;
            }
            this.IsBuffAdding = true;
            if (BuffUser == this.BChar && !BuffTaker.Info.Ally && addedbuff.BuffData.Debuff && 
              RandomManager.RandomPer(this.BChar.GetRandomClass().Main, 100, (int)(2 * this.Usestate_F.GetStat.reg)))
            {
                BuffTaker.BuffAdd(addedbuff.BuffData.Key, this.BChar);
            }
            this.IsBuffAdding = false;
        }
        private bool IsBuffAdding;
    }
}