using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

namespace OperatorBossMod_Remake
{
    public class B_Operator_Phase1_0 : Buff
    {
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusStat.def = -10f * base.StackNum;
            this.PlusPerStat.Damage = -10 * base.StackNum;
            this.PlusPerStat.Heal = -10 * base.StackNum;
        }
    }
}