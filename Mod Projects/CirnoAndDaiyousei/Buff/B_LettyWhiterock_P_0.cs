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
    /// 彻骨深寒
    /// 自身的速度每比调查员方高出1，攻击力与治疗力增加5%。
    /// </summary>
    public class B_LettyWhiterock_P_0 : Buff, IP_BuffAddAfter, IP_PlayerTurn//, IP_BattleStart_Ones
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    int Speed = this.BChar.GetStat.spd - PlayData.PartySpeed;
        //    this.PlusPerStat.Damage = Speed > 0 ? Speed * 5 : 0;
        //    this.PlusPerStat.Heal = Speed > 0 ? Speed * 5 : 0;
        //}
        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            int Speed = this.BChar.GetStat.spd - PlayData.PartySpeed;
            //Debug.Log(this.BChar.GetStat.spd + "," + PlayData.PartySpeed + "," + BattleSystem.instance.PartySpeed);
            this.PlusPerStat.Damage = Speed > 0 ? Speed * 5 : 0;
            this.PlusPerStat.Heal = Speed > 0 ? Speed * 5 : 0;
        }
        //public void BattleStart(BattleSystem Ins)
        //{
        //    foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
        //    {
        //        battleChar.BuffAdd("B_LettyWhiterock_T_0", this.BChar);
        //    }
        //}
        public void Turn()
        {
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                battleChar.BuffAdd("B_LettyWhiterock_T_0", this.BChar);
            }
        }
    }
}