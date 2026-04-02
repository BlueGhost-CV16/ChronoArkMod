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
	/// 「黑曜石之书」
	/// 只能指向魔法书，揭露指向魔法书的真名。
	/// </summary>
    public class S_Koakuma_P_10_0 : Skill_Extended_SelectBook
    {
        public override bool SkillTargetSelectExcept(Skill ExceptSkill)
        {
            bool MagicBook = false;
            if (!ExceptSkill.Master.IsLucyNoC)
            {
                foreach (Skill_Extended extended in ExceptSkill.AllExtendeds)
                {
                    if (extended is Skill_Extended_MagicBook)
                    {
                        MagicBook = true;
                        break;
                    }
                }
            }
            return ExceptSkill.Master.IsLucyNoC || !MagicBook || base.SkillTargetSelectExcept(ExceptSkill);
        }
        public override void SkillTargetSingle(List<Skill> Targets)
        {
            base.SkillTargetSingle(Targets);
            foreach (Skill_Extended skill_Extended in Targets[0].AllExtendeds)
            {
                if (skill_Extended is Skill_Extended_MagicBook)
                {
                    //Meirin_skill = true;
                    Skill_Extended_MagicBook SE = skill_Extended as Skill_Extended_MagicBook;
                    if (!SE.Koakuma_Named)
                    {
                        SE._KoakumaNamed();
                    }
                    //break;
                }
            }
        }
    }
}