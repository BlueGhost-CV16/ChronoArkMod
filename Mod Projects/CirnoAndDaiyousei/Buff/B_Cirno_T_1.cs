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
	/// 冻结
	/// 无法行动。
	/// </summary>
    public class B_Cirno_T_1 : Buff//, IP_DamageTakeChange
    {
        //public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        //{
        //    if (this.Usestate_F.BuffFind("B_Cirno_S_R_2") && NODEF && Dmg > 0)
        //    {
        //        return 1;
        //    }
        //    else
        //    {
        //        return Dmg;
        //    }
        //}
        public override void Init()
        {
            base.Init();
            if (BattleSystem.instance != null && (this.BChar.BuffFind("B_Cirno_S_R_3") || this.BChar.BuffFind("B_Daiyousei_S_R_Ex") || this.BChar.BuffFind("B_Musoutensei_Cirno_0")))
            {
                this.PlusStat.Stun = false;
            }
            else
            {
                this.PlusStat.Stun = true;
            }
            if (base.Usestate_F.BuffFind("B_Cirno_S_R_2") && this.BChar.Info.Ally)
            {
                this.PlusStat.PerfectShield = true;
            }
            else
            {
                this.PlusStat.def = 60f;
            }
        }
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            if (!this.BChar.Info.Ally)
            {
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar, false, 0, false, -1, false);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar, false, 0, false, -1, false);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar, false, 0, false, -1, false);
                this.BChar.BuffAdd(GDEItemKeys.Buff_B_Common_CCRsis, this.BChar, false, 0, false, -1, false);
            }
        }
    }
}