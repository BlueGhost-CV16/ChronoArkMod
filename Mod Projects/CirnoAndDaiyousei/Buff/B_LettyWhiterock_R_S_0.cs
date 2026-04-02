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
    /// <color=#E0FFFF>永冬之境</color>
    /// 该角色施加的[寒气]的持续时间变为无限。
    /// </summary>
    public class B_LettyWhiterock_R_S_0 : Buff, IP_BuffAddAfter
    {
        private bool Ones = false;
        public override void Init() 
        {
            base.Init();
            this.OnePassive = true;
        }
        //public override void BuffStat()
        //{
        //    base.BuffStat();
        //    if (!Ones)
        //    {
        //        Ones = true;
        //        foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
        //        {
        //            if (battleChar.BuffFind("B_LettyWhiterock_T_0"))
        //            {
        //                foreach (StackBuff stackBuff2 in battleChar.BuffReturn("B_LettyWhiterock_T_0")?.StackInfo)
        //                {
        //                    stackBuff2.RemainTime = 0;
        //                }
        //                battleChar.BuffReturn("B_LettyWhiterock_T_0")?.DestroyBuff = true;
        //                battleChar.BuffReturn("B_LettyWhiterock_T_0")?.TimeUseless = true;
        //            }
        //        }
        //    }
        //}
        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (!Ones)
            {
                Ones = true;
                foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                {
                    if (battleChar.BuffFind("B_LettyWhiterock_T_0"))
                    {
                        foreach (StackBuff stackBuff2 in battleChar.BuffReturn("B_LettyWhiterock_T_0")?.StackInfo)
                        {
                            stackBuff2.RemainTime = 0;
                        }
                        //battleChar.BuffReturn("B_LettyWhiterock_T_0").DestroyBuff = true;
                        battleChar.BuffReturn("B_LettyWhiterock_T_0").TimeUseless = true;
                        //battleChar.BuffReturn("B_LettyWhiterock_T_0").Timer.fillAmount = 0;
                    }
                }
            }
            if (BuffUser == this.BChar && addedbuff.BuffData.Key == "B_LettyWhiterock_T_0")
            {
                stackBuff.RemainTime = 0;
                //addedbuff.DestroyBuff = true;
                addedbuff.TimeUseless = true;
                //addedbuff.Timer.fillAmount = 0;
            }
        }
    }
}