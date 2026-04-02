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
	/// 「黑曜石的因果目录」
	/// 揭露手中所有魔法书的真名。
	/// </summary>
    public class S_Koakuma_P_10_1 : Skill_Extended_SelectBook
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
            {
                foreach (Skill_Extended skill_Extended in skill.AllExtendeds)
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
}