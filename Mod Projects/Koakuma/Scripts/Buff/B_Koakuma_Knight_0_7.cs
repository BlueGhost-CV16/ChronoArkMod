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
    /// 荣誉
    /// 放逐牌库中的技能每被移除1张，获得1点魔力。
    /// 当前魔力：&a。
    /// </summary>
    public class B_Koakuma_Knight_0_7 : Buff, IP_BuffAddAfter
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (BuffTaker == this.BChar && BuffTaker.Info.Ally && !addedbuff.BuffData.Debuff && stackBuff.RemainTime != 0)
            {
                stackBuff.RemainTime++;
            }
        }
    }
}