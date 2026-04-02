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
using EItem;
namespace Mokou
{
    /// <summary>
    /// 「永夜归返」
    /// 本阶段内，辉夜会在接下来的5回合内发出强大的攻击，如果每回合结束时没有造成角色死亡，获得额外的奖励。
    /// 辉夜会在每回合开始时恢复全部生命值。辉夜失去生命值时，友方获得其失去的生命值10%的防护墙。
    /// </summary>
    public class B_Kaguya_S_6:Buff, IP_TurnEndButtonEnemy, IP_PlayerTurn, IP_HPChange1, IP_TurnEnd//, IP_DamageChange
    {
        public bool MainBuffCheck()
        {
            if (this.MainBuff == null)
            {
                this.MainBuff = (this.BChar.BuffReturn("B_Kaguya_P", false) as B_Kaguya_P);
            }
            return this.MainBuff != null;
        }
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Damage = 15;
            this.PlusStat.maxhp = 200;
            this.PlusStat.hit = 12f;
            this.MainBuffCheck();
            this.OnePassive = true;
            //PlayData.BattleNoGameover = true;
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", turn_complete.ToString());
        }
        //public int checkCount = 0;
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    checkCount += 1;
        //    if (checkCount >= 12)
        //    {
        //        checkCount = 0;
        //        while (this.DMG_save > 14)
        //        {
        //            foreach (BattleChar b in BattleSystem.instance.AllyTeam.AliveChars)
        //            {
        //                if (b.BuffFind(GDEItemKeys.Buff_B_Prime_P_0, false) == false)
        //                {
        //                    b.BuffAdd(GDEItemKeys.Buff_B_Prime_P_0, this.BChar, false, 0, false, -1, false);
        //                }
        //                b.BuffReturn(GDEItemKeys.Buff_B_Prime_P_0, false).BarrierHP += 1;
        //            }
        //            this.DMG_save -= 14;
        //        }
        //    }
        //}
        public void HPChange1(BattleChar Char, bool Healed, int PreHPNum, int NewHPNum)
        {
            if (!Healed && NewHPNum < PreHPNum)
            {
                this.DMG_save += PreHPNum - NewHPNum;
            }
            while (this.DMG_save > 5)
            {
                BattleSystem.DelayInput(this.GetBarrier());
                //foreach (BattleChar b in BattleSystem.instance.AllyTeam.AliveChars)
                //{
                //    if (b.BuffFind(GDEItemKeys.Buff_B_Prime_P_0, false) == false)
                //    {
                //        b.BuffAdd(GDEItemKeys.Buff_B_Prime_P_0, this.BChar, false, 0, false, -1, false);
                //    }
                //    b.BuffReturn(GDEItemKeys.Buff_B_Prime_P_0, false).BarrierHP += 1;
                //}
                this.DMG_save -= 5;
            }
        }
        public IEnumerator GetBarrier()
        {
            BattleSystem.instance.AllyTeam.partybarrier.BarrierHP += 1;
            //foreach (BattleChar b in BattleSystem.instance.AllyTeam.AliveChars)
            //{
            //    if (!b.BuffFind(GDEItemKeys.Buff_B_Prime_P_0, false))
            //    {
            //        b.BuffAdd(GDEItemKeys.Buff_B_Prime_P_0, this.BChar, false, 0, false, -1, false);
            //    }
            //    b.BuffReturn(GDEItemKeys.Buff_B_Prime_P_0, false).BarrierHP += 1;
            //}
            yield break;
        }
        public void Turn()
        {
            this.BChar.Heal(this.BChar, (float)this.BChar.Info.get_stat.maxhp, true, true, null);
            if (this.BChar.HP != this.BChar.Info.get_stat.maxhp)
            {
                this.BChar.HP = this.BChar.Info.get_stat.maxhp;
            }
            this.DMG_save = 0;
        }
        public void TurnEndButtonEnemy()
        {
            if (turn_count < 5)
            {
                turn_count += 1;
            }
            if (MainBuff.MokouMode || !MainBuff.isDead && !this.willDead)
            {
                turn_complete += 1;
            }
            if (!MainBuff.MokouMode)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.Chars)
                {
                    if (battleChar.IsDead)
                    {
                        battleChar.IsDead = false;
                        battleChar.Recovery = battleChar.Info.get_stat.maxhp;
                        battleChar.HP = battleChar.Info.get_stat.maxhp;
                        //battleChar.Heal(battleChar, (float)battleChar.Info.get_stat.maxhp, false, true, null);
                        battleChar.BuffAdd("B_Kaguya_S_6_0", this.BChar, false, 0, false, -1, false);
                    }
                }
            }
        }
        public void TurnEnd()
        {
            
        }
        //public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        //{
        //    if (!MainBuff.MokouMode)
        //    {
        //        if (BattleSystem.instance.AllyList.Count == 1 && BattleSystem.instance.AllyList[0].BuffFind(GDEItemKeys.Buff_B_Neardeath, false))
        //        {
        //            Damage = 0;
        //            this.willDead = true;
        //        }
        //    }
        //    else if (BattleSystem.instance.AllyList[0].BuffFind("B_Mokou_0", false))
        //    {
        //        if (BattleSystem.instance.AllyList[0].BuffReturn("B_Mokou_0", false).StackNum == 4 && BattleSystem.instance.AllyList[0].BuffFind(GDEItemKeys.Buff_B_Neardeath, false))
        //        {
        //            Damage = 0;
        //            this.willDead = true;
        //        }
        //    }
        //    return Damage;
        //}
        public bool willDead = false;
        public int DMG_save = 0;
        public int turn_count = 0;
        public int turn_complete = 0;
        public B_Kaguya_P MainBuff;
    }
}