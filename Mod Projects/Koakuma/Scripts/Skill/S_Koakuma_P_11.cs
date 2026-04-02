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
	/// 解读：使用时，抽取1个技能。
	/// </summary>
    public class S_Koakuma_P_11 : Skill_Extended_MagicBook
    {
        public override void Init()
        {
            base.Init();
            base.ChoiceSkillList_Add("S_Koakuma_P_11_0");
            //base.MagicBook_List.Add(Skill.TempSkill("S_Koakuma_P_11_0").MySkill.Name);
        }
        public override void KoakumaNamed()
        {
            base.KoakumaNamed();
            base.ChoiceSkillList_Add("S_Koakuma_P_11_1");
            //base.MagicBook_List.Add(Skill.TempSkill("S_Koakuma_P_11_1").MySkill.Name);
        }
    }
}