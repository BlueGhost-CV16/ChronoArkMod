using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.AI;

namespace OperatorBossMod_Remake
{
    public class P_Operator_Phase3Ex : OperatorBaseBuffPhase3, IP_DamageTakeChange, IP_Dead, IP_SomeOneDead
    {
        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (!NODEF && Hit == this.MyChar.GetBattleChar && User != AllyInside)
            {
                return 0;
            }
            return Dmg;
        }
        //public int DamageTakeChange(BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false)
        //{
        //    if (User!=AllyInside)
        //    {
        //        return 0;
        //    }
        //    return Dmg;
        //}=
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    if (AllyInside != null)
        //    {
        //        if (AllyInside.IsDead)
        //        {
        //            this.MyChar.GetBattleChar.Dead();
        //        }
        //    }
        //}
        public void Dead()
        {
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                battleChar.BuffRemove("B_Operator_Phase3");
            }
        }
        public new void SomeOneDead(BattleChar DeadChar)
        {
            base.SomeOneDead(DeadChar);
            if (AllyInside != null)
            {
                if (AllyInside.IsDead)
                {
                    this.MyChar.GetBattleChar.Dead();
                }
            }
        }
    }
}

