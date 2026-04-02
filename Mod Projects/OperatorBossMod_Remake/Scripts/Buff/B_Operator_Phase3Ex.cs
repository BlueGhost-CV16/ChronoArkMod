using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.AI;

namespace OperatorBossMod_Remake
{
    public class B_Operator_Phase3Ex_Inside : OperatorBaseBuffPhase3, IP_TurnEnd, IP_Dead
    {
        public override void Init()
        {
            base.Init();
            EnforceNum = 0;
        }
        int EnforceNum = 0;
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusPerStat.Damage = 20 * EnforceNum;
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            (this.MyChar.GetBattleChar as BattleEnemy).CharObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        }
        public void TurnEnd()
        {
            if (AllyInside != null)
            {
                AllyInside.Damage(this.MyChar.GetBattleChar, 5, false, true);
                this.MyChar.GetBattleChar.Heal(this.MyChar.GetBattleChar, 0, 5, 0);
            }
            EnforceNum += 1;
        }
        public void Dead()
        {
            AllyInside.BuffRemove("B_Operator_Phase3", true);
        }
    }
    public class B_Operator_Phase3Ex_Outside : OperatorBaseBuffPhase3, IP_TurnEnd
    {
        public override void Init()
        {
            base.Init();
            EnforceNum = 0;
            //UnityEngine.Debug.Log("atk" + this.MyChar.GetBattleChar.GetStat.atk);
            //UnityEngine.Debug.Log("def" + this.MyChar.GetBattleChar.GetStat.def);
            //UnityEngine.Debug.Log("cri" + this.MyChar.GetBattleChar.GetStat.cri);
            //UnityEngine.Debug.Log("dod" + this.MyChar.GetBattleChar.GetStat.dod);
            //UnityEngine.Debug.Log("hit" + this.MyChar.GetBattleChar.GetStat.hit);
            //UnityEngine.Debug.Log("RES_CC" + this.MyChar.GetBattleChar.GetStat.RES_CC);
            //UnityEngine.Debug.Log("RES_DEBUFF" + this.MyChar.GetBattleChar.GetStat.RES_DEBUFF);
            //UnityEngine.Debug.Log("RES_DOT" + this.MyChar.GetBattleChar.GetStat.RES_DOT);
        }
        int EnforceNum = 0;
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusPerStat.Damage = 20 * EnforceNum;
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            (this.MyChar.GetBattleChar as BattleEnemy).CharObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        }
        public void TurnEnd()
        {
            foreach(BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (battleChar != AllyInside)
                {
                    battleChar.Damage(this.MyChar.GetBattleChar, 5, false, true);
                    this.MyChar.GetBattleChar.Heal(this.MyChar.GetBattleChar, 0, 5, 0);
                }
            }
            EnforceNum += 1;
        }
    }

}

