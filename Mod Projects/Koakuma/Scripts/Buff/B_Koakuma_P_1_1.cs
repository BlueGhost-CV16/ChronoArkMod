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
    /// 红宝石的天作之合
    /// 持续时间内，所有拥有该增益的友军，最大体力值，攻击力，治疗力，防御力，闪避率，命中率，暴击率，痛苦/干扰/减益减益成功率与抵抗率，均变为所以拥有该增益的友军中的最高值。
    /// 回合开始时，重新计算1次。
    /// </summary>
    public class B_Koakuma_P_1_1 : Buff, IP_BuffAddAfter
    {
        BV_Koakuma_P_1_1 MainP;
        public override void Init()
        {
            base.Init();
            if (BattleSystem.instance != null)
            {
                if (BattleSystem.instance.GetBattleValue<BV_Koakuma_P_1_1>() == null)
                {
                    //Debug.Log("新建BV");
                    BattleSystem.instance.BattleValues.Add(new BV_Koakuma_P_1_1());
                }
                MainP = BattleSystem.instance.GetBattleValue<BV_Koakuma_P_1_1>();
                MainP.UpdateStat(this.BChar);
            }
        }
        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            this.PlusStat = MainP.UpdateStat(this.BChar);
        }
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            MainP.RemoveStat(this.BChar);
        }
    }
}