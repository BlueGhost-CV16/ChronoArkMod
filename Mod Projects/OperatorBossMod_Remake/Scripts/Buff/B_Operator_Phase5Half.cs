using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Policy;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.AI;

namespace OperatorBossMod_Remake
{
    public class B_Operator_Phase5Half : Buff, IP_WaitButton
    {
        public override void Init()
        {
            this.PlusStat.Stun = true;
            num = 10;
            MasterAudio.FadeBusToVolume("BGM", 0, 0.5f);
        }
        private int num = 10;
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", num.ToString());
        }
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            MasterAudio.FadeBusToVolume("BGM", 1, 0.5f);
            BattleEnemy MyBoss = BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == "Boss_Operator");
            (MyBoss?.Ai as AI_Operator).Phase = 5;
        }
        public void UseWaitButton()
        {
            this.BE?.gameObject.SetActive(true);
            num -= 1;
            if (num <= 0)
            {
                this.SelfDestroy();
            }
        }
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    this.BE?.gameObject.SetActive(true);
        //}
    }
}

