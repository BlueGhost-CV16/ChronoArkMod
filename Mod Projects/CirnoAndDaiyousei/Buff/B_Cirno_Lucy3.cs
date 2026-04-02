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
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 本回合内，每产生一次冻结，回复1点费用并抽取1个技能。
	/// 剩余次数：&a
	/// </summary>
    public class B_Cirno_Lucy3:Buff, IP_BuffAddAfter
    {
		public int LeftTime = 4;
        public override void Init()
        {
            base.Init();
            LeftTime = 4;
        }
        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (addedbuff.BuffData.Key == "B_Cirno_T_1" && LeftTime >= 1)
            {
                BattleSystem.instance.AllyTeam.AP += 1;
                BattleSystem.instance.AllyTeam.Draw(1);
                LeftTime -= 1;
            }
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", LeftTime.ToString());
        }
    }
}