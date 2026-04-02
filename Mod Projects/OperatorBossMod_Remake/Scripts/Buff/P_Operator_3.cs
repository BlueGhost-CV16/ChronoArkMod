using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.AI;

namespace OperatorBossMod_Remake
{
    public class P_Operator_3 : Buff,IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void Turn()
        {
            List<BattleChar> list = new List<BattleChar>();
            foreach(BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (!battleChar.BuffFind("B_Operator_FinalControl"))
                {
                    list.Add(battleChar);
                }
            }
            if (list.Count != 0)
            {
                BattleSystem.DelayInput(BattleSystem.instance.ForceAction(this.MyChar.GetBattleChar.Skills[6], list.Random(), false, false, true));
            }
        }
    }
    public class B_Operator_FinalControl : Buff, IP_WaitButton
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusStat.Stun = true;
        }
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    this.BE?.gameObject.SetActive(true);
        //}
        public void UseWaitButton()
        {
            BattleSystem.DelayInputAfter(this.ReActive());
        }
        private IEnumerator ReActive()
        {
            this.BE?.gameObject.SetActive(true);
            yield return new WaitForFixedUpdate();
        }
    }
}

