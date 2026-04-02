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
    /// 硕果累累
    /// 回合开始时，如果该角色拥有的“大酱的照料”的增益层数不为3，消耗该增益的层数，获得等量层数的“大酱的照料”直至3层。
    /// </summary>
    public class B_Daiyousei_S_5:Buff, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.atk = this.StackNum;
            this.PlusStat.reg = this.StackNum;
            //if (this.StackNum >= this.BuffData.MaxStack)
            //{
            //    BattleSystem.DelayInputAfter(Draw());
            //    //this.SelfDestroy();
            //    //foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
            //    //{
            //    //    if (battleAlly.Overload > 0)
            //    //    {
            //    //        battleAlly.Overload--;
            //    //    } 
            //    //}
            //    //BattleSystem.instance.AllyTeam.AP += 2;
            //    //BattleSystem.instance.AllyTeam.Draw(2);
            //}
        }
        //public IEnumerator Draw()
        //{
        //    yield return null;
        //    this.SelfDestroy();
        //    foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
        //    {
        //        if (battleAlly.Overload > 0)
        //        {
        //            battleAlly.Overload--;
        //        }
        //    }
        //    BattleSystem.instance.AllyTeam.AP += 2;
        //    BattleSystem.instance.AllyTeam.Draw(2);
        //    yield break;
        //}
        public void Turn()
        {
            Num1 = this.StackNum;
            Num2 = this.BChar.BuffFind("B_Daiyousei_0") ? this.BChar.BuffReturn("B_Daiyousei_0").StackNum : 0;
            while (3 - Num2 > 0 && Num1 > 0)
            {
                Num1--;
                Num2++;
                this.BChar.BuffAdd("B_Daiyousei_0", Usestate_F);
                this.SelfStackDestroy();
            }
        }
        private int Num1 = 0;
        private int Num2 = 0;
    }
}