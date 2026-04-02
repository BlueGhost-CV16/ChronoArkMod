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
    /// 香气
    /// 攻击命中时减少1层。
    /// 每当[香气]的叠加层数减少1层时，向随机敌人施加1层[腐败]（优先选择[腐败]层数未满的敌人）。
    /// </summary>
    public class B_AkiMinoriko_P_S : Buff, IP_AkiMinoriko_Update, IP_HealChange, IP_BuffAdd//, IP_Healed, IP_SkillUse_Target
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void BuffStat()
        {
            base.BuffStat();
            if (BattleSystem.instance != null && this.Usestate_L.BuffFind("B_AkiMinoriko_R_1_S"))
            {
                this.PlusStat.HEALTaken = 8f * this.StackNum;
            }
            else
            {
                this.PlusStat.HEALTaken = 4f * this.StackNum;
            }
        }
        //public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
        //{
        //    if (HealedChar == this.BChar && HealNum >= 1 && HealedChar.HP == HealedChar.Recovery)
        //    {
        //        if (base.StackNum == 1)
        //        {
        //            this.AkiMinoriko_Update();
        //        }
        //        this.SelfStackDestroy();
        //    }
        //}
        public void HealChange(BattleChar Healer, BattleChar HealedChar, ref int HealNum, bool Cri, ref bool Force)
        {
            if (HealedChar == this.BChar && HealNum >= 1 && (HealedChar.HP == HealedChar.Recovery || !HealedChar.Info.Ally))
            {
                if (base.StackNum == 1)
                {
                    this.AkiMinoriko_Update();
                }
                this.SelfStackDestroy();
            }
        }
        //public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        //{
        //    if (hit.Info.Ally != this.BChar.Info.Ally && SP.SkillData.IsDamage)
        //    {
        //        this.SelfStackDestroy();
        //    }
        //}
        public override void DestroyByTurn()
        {
            base.DestroyByTurn();
            EX_AkiMinoriko_P.DebuffAdd(this.Usestate_F);
            //List<BattleChar> CharList = new List<BattleChar>();
            //CharList.AddRange(BattleSystem.instance.EnemyList);
            //foreach (BattleChar battleChar in BattleSystem.instance.EnemyList)
            //{
            //    if (battleChar.BuffFind("B_AkiMinoriko_P_T") && battleChar?.BuffReturn("B_AkiMinoriko_P_T")?.StackNum >=
            //      battleChar?.BuffReturn("B_AkiMinoriko_P_T")?.BuffData?.MaxStack)
            //    {
            //        CharList.Remove(battleChar);
            //    }
            //}
            //BattleChar MainChar = CharList.Count > 0 ? CharList.Random(this.BChar.GetRandomClass().Main) :
            //  BattleSystem.instance.EnemyList.Random(this.BChar.GetRandomClass().Main);
            //MainChar?.BuffAdd("B_AkiMinoriko_P_T", this.BChar);
        }
        public void AkiMinoriko_Update()
        {
            EX_AkiMinoriko_P.DebuffAdd(this.Usestate_F);
            //List<BattleChar> CharList = new List<BattleChar>();
            //CharList.AddRange(BattleSystem.instance.EnemyList);
            //foreach (BattleChar battleChar in BattleSystem.instance.EnemyList)
            //{
            //    if (battleChar.BuffFind("B_AkiMinoriko_P_T") && battleChar?.BuffReturn("B_AkiMinoriko_P_T")?.StackNum >=
            //      battleChar?.BuffReturn("B_AkiMinoriko_P_T")?.BuffData?.MaxStack)
            //    {
            //        CharList.Remove(battleChar);
            //    }
            //}
            //BattleChar MainChar = CharList.Count > 0 ? CharList.Random(this.BChar.GetRandomClass().Main) :
            //  BattleSystem.instance.EnemyList.Random(this.BChar.GetRandomClass().Main);
            //MainChar?.BuffAdd("B_AkiMinoriko_P_T", this.BChar);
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
                //    if (battleChar.BuffFind("B_AkiMinoriko_P_T") && battleChar?.BuffReturn("B_AkiMinoriko_P_T")?.StackNum >=
                //      battleChar?.BuffReturn("B_AkiMinoriko_P_T")?.BuffData?.MaxStack)
                //    {
                //        CharList.Remove(battleChar);
                //    }
                //}
                //BattleChar MainChar = CharList.Count > 0 ? CharList.Random(this.BChar.GetRandomClass().Main) :
                //  BattleSystem.instance.EnemyList.Random(this.BChar.GetRandomClass().Main);
                for (int i = 0; i < base.StackNum; i++)
                {
                    EX_AkiMinoriko_P.DebuffAdd(this.Usestate_F);
                    //MainChar?.BuffAdd("B_AkiMinoriko_P_T", this.BChar);
                }
            }
        }
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            if (BuffTaker == this.BChar && addedbuff.BuffData.Key == "B_AkiMinoriko_P_S" && BuffTaker.BuffFind("B_AkiMinoriko_P_S"))
            {
                Buff MainBuff = BuffTaker.BuffReturn("B_AkiMinoriko_P_S");
                if (MainBuff.StackNum >= MainBuff.BuffData.MaxStack)
                {
                    EX_AkiMinoriko_P.DebuffAdd(this.Usestate_F);
                }
            }
        }
    }
}