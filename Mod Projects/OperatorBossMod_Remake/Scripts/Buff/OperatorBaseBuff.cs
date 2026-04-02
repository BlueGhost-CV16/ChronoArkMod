using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

namespace OperatorBossMod_Remake
{
    public class OperatorBaseBuff : Buff, IP_BuffAdd, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.Phase_Check();
        }
        public void Turn()
        {
            this.Phase_Check();
        }
        public void Phase_Check()
        {
            if (MyBoss == null)
            {
                MyBoss = BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Find((BattleChar a) => a.Info.KeyData == "Boss_Operator") as BattleEnemy;
            }
            if (Pillar_0 == null)
            {
                Pillar_0 = BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Find((BattleChar a) => a.Info.KeyData == "Operator_Pillar_0") as BattleEnemy;
            }
            if (Pillar_1 == null)
            {
                Pillar_1 = BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Find((BattleChar a) => a.Info.KeyData == "Operator_Pillar_1") as BattleEnemy;
            }
            if (Pillar_2 == null)
            {
                Pillar_2 = BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Find((BattleChar a) => a.Info.KeyData == "Operator_Pillar_2") as BattleEnemy;
            }
            if (Pillar_3 == null)
            {
                Pillar_3 = BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Find((BattleChar a) => a.Info.KeyData == "Operator_Pillar_3") as BattleEnemy;
            }
            if (this.MainAI == null)
            {
                this.MainAI = ((MyBoss as BattleEnemy).Ai as AI_Operator);
            }
            if (Boss_and_Pillars.Count == 0)
            {
                Boss_and_Pillars.Add(MyBoss);
                Boss_and_Pillars.Add(Pillar_0);
                Boss_and_Pillars.Add(Pillar_1);
                Boss_and_Pillars.Add(Pillar_2);
                Boss_and_Pillars.Add(Pillar_3);
            }
        }
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            if (BuffTaker is BattleEnemy)
            {
                if (BuffTaker != MyBoss && Boss_and_Pillars.Contains(BuffTaker as BattleEnemy))
                {
                    if (addedbuff.BuffData.BuffTag.Key == "CrowdControl")
                    {
                        MyBoss.BuffAdd(addedbuff.BuffData.Key, BuffUser, PlusTagPer: 999);
                    }
                }
            }
        }
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //}
        public BattleEnemy MyBoss;
        public BattleEnemy Pillar_0;
        public BattleEnemy Pillar_1;
        public BattleEnemy Pillar_2;
        public BattleEnemy Pillar_3;
        public AI_Operator MainAI;
        public List<BattleEnemy> Boss_and_Pillars= new List<BattleEnemy>();
    }
}

