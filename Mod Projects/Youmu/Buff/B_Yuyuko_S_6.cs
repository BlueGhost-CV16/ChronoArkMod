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
	/// 幽蝶「Ghost Spot　- 樱花 -」
	/// </summary>
    public class B_Yuyuko_S_6:Buff, IP_PlayerTurn, IP_WakeStun
    {
        public bool MainPCheck()
        {
            if (this._MainP == null)
            {
                this._MainP = (this.BChar.BuffReturn("B_Yuyuko_P", false) as B_Yuyuko_P);
            }
            return this._MainP != null;
        }
        public override void Init()
        {
            base.Init();
            this.MainPCheck();
            this.PlusPerStat.Heal = 50;
        }
        public void Turn()
        {
            if (_MainP.TurnCount % 3 == 0)
            {
                this.PlusPerStat.Damage = 25;
            }
            else
            {
                this.PlusPerStat.Damage = 0;
            }
        }
        public void WakeStun()
        {
            this.SelfDestroy();
        }
        public B_Yuyuko_P _MainP;
    }
}