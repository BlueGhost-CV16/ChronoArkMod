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
	/// BOSS-防护结界
	/// </summary>
    public class B_Youmu_Limit_Boss:Buff, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            PlusStat.Stun = true;
            PlusStat.PerfectShield = true;
        }
        public void Turn()
        {
            this.SelfDestroy();
        }
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            //if (!this.BChar.Info.Ally)
            //{
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar);
            //}
        }
    }
}