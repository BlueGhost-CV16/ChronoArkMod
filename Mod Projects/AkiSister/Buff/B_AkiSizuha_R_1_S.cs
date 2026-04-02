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
namespace AkiSister
{
	/// <summary>
	/// 秋意渐浓
	/// 回合结束时，令拥有[秋月]的所有友军，延长其拥有的[秋意]持续时间1回合。
	/// </summary>
    public class B_AkiSizuha_R_1_S : Buff, IP_TurnEnd
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void TurnEnd()
        {
            foreach (BattleChar battleChar in this.BChar.MyTeam.AliveChars)
            {
                if (battleChar.BuffFind("B_AkiSizuha_P_S") && battleChar.BuffFind("B_AkiSizuha_4_S"))
                {
                    foreach (StackBuff stackBuff in battleChar.BuffReturn("B_AkiSizuha_4_S").StackInfo)
                    {
                        if (stackBuff.RemainTime != 0)
                        {
                            stackBuff.RemainTime++;
                        }
                    }
                }
            }
        }
    }
}