using System;
using System.Collections;
using System.Collections.Generic;
using ChronoArkMod;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

namespace OperatorBossMod_Remake
{
    public class P_Operator_2 : Buff, IP_BuffAddAfter
    {
        public override void Init()
        {
            base.Init();
            BattleSystem.DelayInput(OperatorText.Phase5(this.MyChar.GetBattleChar));
            //AI_Operator MainAI = (this.MyChar.GetBattleChar as BattleEnemy).Ai as AI_Operator;
            (this.MyChar.GetBattleChar as BattleEnemy).ChangeSprite(ModManager.getModInfo("OperatorBossMod_Remake").
              assetInfo.GetAssetBundle("operator_bossmod-modtheark.asset").
              LoadAsset<GameObject>("Assets/Operator_BossMod-ModtheArk/MainBoss_Battle/MainBoss_Battle_P5.prefab"));
            this.PlusStat.HIT_DOT = 300;
            this.PlusStat.HIT_DEBUFF = 300;
            this.PlusStat.HIT_CC = 300;
        }
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //}
        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (!Ones)
            {
                Ones = true;
                foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
                {
                    Buff buffAlpha = battleChar.BuffReturn("B_Operator_P_1_Alpha");
                    if (buffAlpha != null)
                    {
                        foreach (StackBuff stackBuff1 in buffAlpha.StackInfo)
                        {
                            stackBuff1.RemainTime = 0;
                        }
                        buffAlpha.TimeUseless = true;
                    }
                    Buff buffBeta = battleChar.BuffReturn("B_Operator_P_1_Beta");
                    if (buffBeta != null)
                    {
                        foreach (StackBuff stackBuff1 in buffBeta.StackInfo)
                        {
                            stackBuff1.RemainTime = 0;
                        }
                        buffBeta.TimeUseless = true;
                    }
                    Buff buffGamma = battleChar.BuffReturn("B_Operator_P_1_Gamma");
                    if (buffGamma != null)
                    {
                        foreach (StackBuff stackBuff1 in buffGamma.StackInfo)
                        {
                            stackBuff1.RemainTime = 0;
                        }
                        buffGamma.TimeUseless = true;
                    }
                }
            }
            else
            {
                if (BuffUser == this.MyChar.GetBattleChar && Keys.Contains(addedbuff.BuffData.Key))
                {
                    stackBuff.RemainTime = 0;
                    addedbuff.TimeUseless = true;
                }
            }
        }
        private readonly List<string> Keys = new List<string>()
        {
            "B_Operator_P_1_Alpha",
            "B_Operator_P_1_Beta",
            "B_Operator_P_1_Gamma"
        };
        private bool Ones = false;
    }
}

