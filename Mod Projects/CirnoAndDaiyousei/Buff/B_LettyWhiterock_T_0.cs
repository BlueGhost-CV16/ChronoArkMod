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
    /// 寒气
    /// </summary>
    public class B_LettyWhiterock_T_0 : Buff, IP_BuffAdd, IP_BuffAddAfter
    {
        private int upstat = 1;
        private bool Sun = false;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            Sun = !this.BChar.BuffFind("B_LettyWhiterock_S_0");
            this.PlusStat.spd = Sun ? -(this.StackNum + 1) / 2 : 0;
            int num = Sun ? -this.upstat : 0;
            this.PlusPerStat.Damage = num;
            this.PlusPerStat.Heal = num;
            this.PlusStat.hit = num;
            this.PlusStat.dod = num;
            this.PlusStat.cri = num;
            this.PlusStat.def = num;
            this.PlusStat.HIT_CC = num;
            this.PlusStat.HIT_DEBUFF = num;
            this.PlusStat.HIT_DOT = num;
        }
        public override void BuffStat()
        {
            base.BuffStat();
            this.upstat = (base.StackNum * base.StackNum + base.StackNum) / 2;
            Sun = !this.BChar.BuffFind("B_LettyWhiterock_S_0");
            this.PlusStat.spd = Sun ? -(this.StackNum + 1) / 2 : 0;
            int num = Sun ? -this.upstat : 0;
            this.PlusPerStat.Damage = num;
            this.PlusPerStat.Heal = num;
            this.PlusStat.hit = num;
            this.PlusStat.dod = num;
            this.PlusStat.cri = num;
            this.PlusStat.def = num;
            this.PlusStat.HIT_CC = num;
            this.PlusStat.HIT_DEBUFF = num;
            this.PlusStat.HIT_DOT = num;
            if (this.TimeUseless)
            {
                this.Timer.fillAmount = 0;
            }
        }
        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (BuffTaker == this.BChar && addedbuff.BuffData.Key == "B_LettyWhiterock_S_0")
            {
                Sun = !this.BChar.BuffFind("B_LettyWhiterock_S_0");
                this.PlusStat.spd = Sun ? -(this.StackNum + 1) / 2 : 0;
                int num = Sun ? -this.upstat : 0;
                this.PlusPerStat.Damage = num;
                this.PlusPerStat.Heal = num;
                this.PlusStat.hit = num;
                this.PlusStat.dod = num;
                this.PlusStat.cri = num;
                this.PlusStat.def = num;
                this.PlusStat.HIT_CC = num;
                this.PlusStat.HIT_DEBUFF = num;
                this.PlusStat.HIT_DOT = num;
            }
        }
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            if (BuffTaker == this.BChar && addedbuff.BuffData.Key == "B_LettyWhiterock_T_0" && base.StackNum >= 8)
            {
                this.BChar.BuffAdd("B_Cirno_T_1", BuffUser/*, PlusTagPer: -20*/);
            }
        }
    }
}