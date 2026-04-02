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
namespace Koakuma
{   
    /// <summary>
    /// 灵魂
    /// 自身获得的减益效果的持续时间减少 1 回合
    /// 当前魔力：&a。
    /// </summary>
    public class B_Koakuma_Knight_0_6 : Buff, IP_BuffAddAfter
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (BuffTaker == this.BChar && BuffTaker.Info.Ally && addedbuff.BuffData.Debuff)
            {
                if (stackBuff.RemainTime > 1)
                {
                    stackBuff.RemainTime--;
                }
                else if(stackBuff.RemainTime != 0)
                {
                    addedbuff.SelfDestroy();
                }
            }
        }
    }
}