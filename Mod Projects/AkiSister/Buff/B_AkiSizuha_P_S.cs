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
    /// 秋意
    /// 成功闪避时减少1层。
    /// 每当[秋意]的叠加层数减少1层时，向随机敌人施加1层[凋零]（优先选择[凋零]层数未满的敌人）。
    /// </summary>
    public class B_AkiSizuha_P_S : Buff, IP_Dodge, IP_AkiSizuha_Update, IP_BuffAdd
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void BuffStat()
        {
            base.BuffStat();
            if (BattleSystem.instance != null && this.Usestate_L.BuffFind("B_AkiSizuha_R_1_S"))
            {
                this.PlusStat.dod = 8f * this.StackNum;
            }
            else
            {
                this.PlusStat.dod = 4f * this.StackNum;
            }
        }
        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            if (Char == this.BChar)
            {
                if (base.StackNum == 1)
                {
                    this.AkiSizuha_Update();
                }
                this.SelfStackDestroy();
            }
        }
        public override void DestroyByTurn()
        {
            base.DestroyByTurn();
            EX_AkiSizuha_P.DebuffAdd(this.Usestate_F);
            //List<BattleChar> CharList = new List<BattleChar>();
            //CharList.AddRange(BattleSystem.instance.EnemyList);
            //foreach (BattleChar battleChar in BattleSystem.instance.EnemyList)
            //{
            //    if (battleChar.BuffFind("B_AkiSizuha_P_T") && battleChar?.BuffReturn("B_AkiSizuha_P_T")?.StackNum >=
            //      battleChar?.BuffReturn("B_AkiSizuha_P_T")?.BuffData?.MaxStack)
            //    {
            //        CharList.Remove(battleChar);
            //    }
            //}
            //BattleChar MainChar = CharList.Count > 0 ? CharList.Random(this.BChar.GetRandomClass().Main) :
            //  BattleSystem.instance.EnemyList.Random(this.BChar.GetRandomClass().Main);
            //    MainChar?.BuffAdd("B_AkiSizuha_P_T", this.BChar);
        }
        public void AkiSizuha_Update()
        {
            EX_AkiSizuha_P.DebuffAdd(this.Usestate_F);
            //List<BattleChar> CharList = new List<BattleChar>();
            //CharList.AddRange(BattleSystem.instance.EnemyList);
            //foreach (BattleChar battleChar in BattleSystem.instance.EnemyList)
            //{
            //    if (battleChar.BuffFind("B_AkiSizuha_P_T") && battleChar?.BuffReturn("B_AkiSizuha_P_T")?.StackNum >=
            //      battleChar?.BuffReturn("B_AkiSizuha_P_T")?.BuffData?.MaxStack)
            //    {
            //        CharList.Remove(battleChar);
            //    }
            //}
            //BattleChar MainChar = CharList.Count > 0 ? CharList.Random(this.BChar.GetRandomClass().Main) :
            //  BattleSystem.instance.EnemyList.Random(this.BChar.GetRandomClass().Main);
            //    MainChar?.BuffAdd("B_AkiSizuha_P_T", this.BChar);
        }
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            if (base.StackNum >= 1)
            {
                //List<BattleChar> CharList = new List<BattleChar>();
                //CharList.AddRange(BattleSystem.instance.EnemyList);
                //foreach (BattleChar battleChar in BattleSystem.instance.EnemyList)
                //{
                //    if (battleChar.BuffFind("B_AkiSizuha_P_T") && battleChar?.BuffReturn("B_AkiSizuha_P_T")?.StackNum >=
                //      battleChar?.BuffReturn("B_AkiSizuha_P_T")?.BuffData?.MaxStack)
                //    {
                //        CharList.Remove(battleChar);
                //    }
                //}
                //BattleChar MainChar = CharList.Count > 0 ? CharList.Random(this.BChar.GetRandomClass().Main) :
                //  BattleSystem.instance.EnemyList.Random(this.BChar.GetRandomClass().Main);
                //if (this.Usestate_L.IsDead)
                //{
                for (int i = 0; i < base.StackNum; i++)
                {
                    EX_AkiSizuha_P.DebuffAdd(this.Usestate_F);
                    //MainChar?.BuffAdd("B_AkiSizuha_P_T", this.BChar);
                }
            }
        }
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            if (BuffTaker == this.BChar && addedbuff.BuffData.Key == "B_AkiSizuha_P_S" && BuffTaker.BuffFind("B_AkiSizuha_P_S"))
            {
                Buff MainBuff = BuffTaker.BuffReturn("B_AkiSizuha_P_S");
                if (MainBuff.StackNum >= MainBuff.BuffData.MaxStack)
                {
                    EX_AkiSizuha_P.DebuffAdd(this.Usestate_F);
                }
            }
        }
    }
}