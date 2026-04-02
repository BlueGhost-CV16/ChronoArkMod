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
namespace Mokou
{
    public class B_Mokou_0:Buff, IP_TurnEndButtonEnemy,/* IP_DamageTakeChange,*/ IP_DamageTakeChange_sumoperation, IP_BattleStart_Ones
    {
        public bool LVCheck()
        {
            if (this.Mokou_LV == null)
            {
                this.Mokou_LV = (this.BChar.Info.Passive as P_Mokou);
            }
            return this.Mokou_LV != null;
        }
        public override void Init()
        {
            this.LVCheck();
            base.Init();
            if (!this.Stack_Check)
            {
                if (BattleSystem.instance != null && this.BChar.BuffFind("B_Kaguya_MokouMode", false))
                {
                    BuffData.MaxStack = 4;
                }
                else if (BattleSystem.instance != null && LVCheck())
                {
                    BuffData.MaxStack = this.Mokou_LV.Mokou_Rebirth_times;
                }
                else
                {
                    BuffData.MaxStack = 3;
                }
                this.Stack_Check =true;
            }
            this.OnePassive = true;
        }
        public override void BuffStat()
        {
            this.PlusStat.maxhp = (12 * base.StackNum);
            this.PlusStat.atk = (float)base.StackNum;
            this.PlusStat.reg = (float)base.StackNum;
            this.PlusStat.hit = (float)(5 * base.StackNum);
            this.PlusStat.cri = (float)(5 * base.StackNum);
            this.PlusStat.RES_CC = (float)(5 * base.StackNum);
            this.PlusStat.RES_DEBUFF = (float)(5 * base.StackNum);
            this.PlusStat.RES_DOT = (float)(5 * base.StackNum);
            this.PlusStat.HIT_CC = (float)(5 * base.StackNum);
            this.PlusStat.HIT_DEBUFF = (float)(5 * base.StackNum);
            this.PlusStat.HIT_DOT = (float)(5 * base.StackNum);
            base.BuffStat();
        }
        public void Refresh()
        {
            this.PlusStat.maxhp = (12 * base.StackNum);
            this.PlusStat.atk = (float)base.StackNum;
            this.PlusStat.reg = (float)base.StackNum;
            this.PlusStat.hit = (float)(5 * base.StackNum);
            this.PlusStat.cri = (float)(5 * base.StackNum);
            this.PlusStat.RES_CC = (float)(5 * base.StackNum);
            this.PlusStat.RES_DEBUFF = (float)(5 * base.StackNum);
            this.PlusStat.RES_DOT = (float)(5 * base.StackNum);
            this.PlusStat.HIT_CC = (float)(5 * base.StackNum);
            this.PlusStat.HIT_DEBUFF = (float)(5 * base.StackNum);
            this.PlusStat.HIT_DOT = (float)(5 * base.StackNum);
        }
        public void TurnEndButtonEnemy()
        {
            foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
            {
                if (this.BChar.BuffFind("B_Mokou_0",false) == true)
                {
                    for (int i = 0; i < this.BChar.BuffReturn("B_Mokou_0").StackNum; i++)
                    {
                        battleChar.BuffAdd("B_Mokou_T_1", this.BChar, false, 0, false, -1, false);
                    }
                }
            }
            for (int i = 0; i < this.BChar.BuffReturn("B_Mokou_0").StackNum; i++)
            {
                this.BChar.BuffAdd("B_Mokou_T_1", this.BChar, false, 0, false, -1, false);
            }
        }
        //public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false,
        //  bool NOEFFECT = false, bool Preview = false)
        //{
        //    if (this.BChar.BuffFind("B_Mokou_0"))
        //    {
        //        if (Hit == this.BChar && Dmg >= base.StackNum)
        //        {
        //            return Dmg - base.StackNum;
        //        }
        //        else if (Hit == this.BChar)
        //        {
        //            return 0;
        //        }
        //    }
        //    return Dmg;
        //}
        public void DamageTakeChange_sumoperation(BattleChar Hit, BattleChar User, int Dmg, bool Cri, ref int PlusDmg, bool NODEF = false,
            bool NOEFFECT = false, bool Preview = false)
        {
            if (this.BChar.BuffFind("B_Mokou_0") && Hit == this.BChar)
            {
                PlusDmg = -base.StackNum * 2;
            }
        }
        public void BattleStart(BattleSystem Ins)
        {
            this.Stack_Check = false;
        }
        private bool Stack_Check = false;
        public P_Mokou Mokou_LV;
    }
}