using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

namespace OperatorBossMod_Remake
{
    public class OperatorBaseBuffPhase3 : Buff, IP_EnemyAwake, IP_BuffAddAfter, IP_SomeOneDead
    {
        public void Inside_Check()
        {
            if (this.Inside == null)
            {
                this.Inside = BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == "Operator_Phase3Ex_Inside");
            }
            if (this.Outside == null)
            {
                this.Outside = BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == "Operator_Phase3Ex_Outside");
            }
            if (this.AllyInside == null)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                {
                    if (battleChar.BuffFind("B_Operator_Phase3"))
                    {
                        this.AllyInside = battleChar;
                        break;
                    }
                }
            }
            if (this.AllyInside != null)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                {
                    if (battleChar.BuffFind("B_Operator_Phase3") && battleChar != this.AllyInside)
                    {
                        battleChar.BuffRemove("B_Operator_Phase3");
                    }
                }
            }
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void EnemyAwake(BattleChar Enemy)
        {
            this.Inside_Check();
        }
        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            this.Inside_Check();
        }
        public void SomeOneDead(BattleChar DeadChar)
        {
            this.Inside_Check();
        }
        public BattleEnemy Inside;
        public BattleEnemy Outside;
        public BattleChar AllyInside;
    }
}

