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
namespace Koakuma
{
    /// <summary>
    /// 术符「强制术式介入」
    /// 触发指向技能的解读，如果指向的技能为魔法书，同时揭露其的真名。
    /// 将一张费用消耗为1的，本回合内可以重复使用的，附带放逐的术符「强制术式介入」置入手中。
    /// </summary>
    public class S_Koakuma_R_1 : Skill_Extended
    {
        //public override bool SkillTargetSelectExcept(Skill ExceptSkill)
        //{
        //    bool MagicBook = false;
        //    if (!ExceptSkill.Master.IsLucy)
        //    {
        //        foreach (Skill_Extended extended in ExceptSkill.AllExtendeds)
        //        {
        //            if (extended is Skill_Extended_MagicBook)
        //            {
        //                MagicBook = true;
        //                break;
        //            }
        //        }
        //    }
        //    return ExceptSkill.Master.IsLucy || !MagicBook || base.SkillTargetSelectExcept(ExceptSkill);
        //}
        //public int Used_Num = 3;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        //public override string DescExtended(string desc)
        //{
        //    return base.DescExtended(desc).Replace("&a", Used_Num.ToString());
        //}
        public override void SkillTargetSingle(List<Skill> Targets)
        {
            base.SkillTargetSingle(Targets);
            foreach (Skill_Extended skill_Extended in Targets[0].AllExtendeds)
            {
                if (skill_Extended is Skill_Extended_Koakuma)
                {
                    Skill_Extended_Koakuma SE = skill_Extended as Skill_Extended_Koakuma;
                    if (!SE.Koakuma_Readed)
                    {
                        SE._KoakumaReaded();
                    }
                    else if (skill_Extended is Skill_Extended_MagicBook)
                    {
                        //Meirin_skill = true;
                        Skill_Extended_MagicBook SE1 = skill_Extended as Skill_Extended_MagicBook;
                        if (!SE1.Koakuma_Named)
                        {
                            SE1._KoakumaNamed();
                        }
                        //break;
                    }
                }
            }
            Skill skill = Skill.TempSkill("S_Koakuma_R_1", this.BChar, this.BChar.MyTeam);
            skill.ExtendedAdd_Battle("SE_Koakuma_R_1");
            //SE_Koakuma_R_1 extended = skill.ExtendedAdd_Battle("SE_Koakuma_R_1") as SE_Koakuma_R_1;
            //if (this.MySkill.ExtendedFind<SE_Koakuma_R_1>()?.Used_Num > 0)
            //{
            //    extended.Used_Num = this.MySkill.ExtendedFind<SE_Koakuma_R_1>().Used_Num + 1;
            //}
            //else
            //{
            //    extended.Used_Num = 1;
            //}
            //skill.isExcept = true;
            //skill.AP = 1;
            //skill.AutoDelete = 1;
            //if (this.Used_Num > 0)
            if (this.BChar.MagicPower_Change(-1))
            {
                BattleSystem.instance.AllyTeam.Add(skill, true);
                //foreach (Skill_Extended Extended in skill.AllExtendeds)
                //{
                //    if (Extended is S_Koakuma_R_1)
                //    {
                //        (Extended as S_Koakuma_R_1).Used_Num = this.Used_Num - 1;
                //    }
                //}
            }
        }
    }
}