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
    public class B_Youmu_R_2_S:Buff, IP_PlayerTurn//, IP_DamageTakeChange
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.Stun = true;
            this.PlusStat.RES_CC = 500f;
            this.PlusStat.RES_DEBUFF = 500f;
            this.PlusStat.RES_DOT = 500f;
        }
        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (User == this.Usestate_F)
            {
                this.PlusStat.Strength = true;
                return 0;
            }
            else
            {
                return Dmg;
            }
        }
        public void Turn()
        {
            if (BChar.Info.Ally)
            {
                SelfDestroy();
            }
        }
    }
}