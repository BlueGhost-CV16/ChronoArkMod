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
    /// 「红叶共鸣」：所有敌人的痛苦、弱化减益持续时间增加1回合。
    /// 1费及以上的技能
    /// </summary>
    public class SkillEn_AkiSizuha_1 : Skill_Extended, IP_DamageChange_sumoperation
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            //this.SkillBasePlus.Target_BaseDMG = 0;
        }
        //public override void Special_PointerEnter(BattleChar Char)
        //{
        //    base.Special_PointerEnter(Char);
        //    this.SkillBasePlusPreview.Target_BaseDMG = 0;
        //    if (EX_AkiSizuha_P.LeafCheck(this.MySkill))
        //    {
        //        int num = 0;
        //        int turn = 0;
        //        foreach (Buff buff in Char.GetBuffs(BattleChar.GETBUFFTYPE.DOT, false))
        //        {
        //            int buff_time = buff.StackInfo[buff.StackNum - 1].RemainTime;
        //            if (buff_time == 0)
        //            {
        //                buff_time = 6;
        //            }
        //            if (buff_time >= turn && buff.DotDMGView() >= num)
        //            {
        //                turn = buff_time;
        //                num = buff.DotDMGView();
        //            }
        //        }
        //        if (turn > 6)
        //        {
        //            turn = 6;
        //        }
        //        this.SkillBasePlusPreview.Target_BaseDMG = num * turn;
        //    }
        //}
        //public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        //{
        //    base.SkillUseSingle(SkillD, Targets);
        //    if (EX_AkiSizuha_P.LeafCheck(this.MySkill))
        //    {
        //        int num = 0;
        //        int turn = 0;
        //        foreach (Buff buff in Targets[0].Buffs)
        //        {
        //            int buff_time = buff.StackInfo[buff.StackNum - 1].RemainTime;
        //            if (buff_time == 0)
        //            {
        //                buff_time = 6;
        //            }
        //            if (buff_time >= turn && buff.DotDMGView() >= num)
        //            {
        //                turn = buff_time;
        //                num = buff.DotDMGView();
        //            }
        //        }
        //        if (turn > 6)
        //        {
        //            turn = 6;
        //        }
        //        this.SkillBasePlus.Target_BaseDMG = num * turn;
        //    }
        //}
        public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
        {
            if (EX_AkiSizuha_P.LeafCheck(this.MySkill))
            {
                int num = 0;
                int turn = 0;
                foreach (Buff buff in Target.Buffs)
                {
                    int buff_time = buff.StackInfo[buff.StackNum - 1].RemainTime;
                    if (buff_time == 0)
                    {
                        buff_time = 6;
                    }
                    if (buff_time >= turn && buff.DotDMGView() >= num)
                    {
                        turn = buff_time;
                        num = buff.DotDMGView();
                    }
                }
                if (turn > 6)
                {
                    turn = 6;
                }
                PlusDamage = num * turn;
            }
        }
        public override bool CanSkillEnforce(Skill MainSkill)
        {
            return MainSkill.IsDamage && MainSkill.AP >= 1 && MainSkill.TargetTypeKey == "enemy";
        }
        //public IEnumerator DebuffEffect()
        //{
        //    foreach (BattleEnemy battleEnemy in BattleSystem.instance.EnemyList)
        //    {
        //        foreach (Buff buff in battleEnemy.GetBuffs(BattleChar.GETBUFFTYPE.DOT, false, false))
        //        {
        //            foreach (StackBuff stackBuff in buff.StackInfo)
        //            {
        //                if (stackBuff.RemainTime != 0)
        //                {
        //                    stackBuff.RemainTime++;
        //                }
        //            }
        //        }
        //        foreach (Buff buff2 in battleEnemy.GetBuffs(BattleChar.GETBUFFTYPE.DEBUFF, false, false))
        //        {
        //            foreach (StackBuff stackBuff2 in buff2.StackInfo)
        //            {
        //                if (stackBuff2.RemainTime != 0)
        //                {
        //                    stackBuff2.RemainTime++;
        //                }
        //            }
        //        }
        //    }
        //    yield return null;
        //    yield break;
        //}
    }
}