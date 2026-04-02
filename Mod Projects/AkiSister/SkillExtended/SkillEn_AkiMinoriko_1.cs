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
	/// 「番薯共鸣」：根据目标持续时间最长的痛苦减益（持续时间无限视为6回合），对目标造成每回合减益伤害量乘以剩余回合数的额外伤害。
	/// 1费及以上单体攻击技能
	/// </summary>
    public class SkillEn_AkiMinoriko_1 : Skill_Extended, IP_DamageChange_sumoperation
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
        //    if (EX_AkiMinoriko_P.PotatoCheck(this.MySkill))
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
        //    if (EX_AkiMinoriko_P.PotatoCheck(this.MySkill))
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
            if (EX_AkiMinoriko_P.PotatoCheck(this.MySkill))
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

    }
}