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
    /// 「萤石之书」
    /// 生成1本随机低稀有度的魔法书。
    /// 解读：放逐该技能，随机展示3本低稀有度的魔法书，选择并生成其中1本。
    /// </summary>
    public class S_Koakuma_P_7 : Skill_Extended_MagicBook
    {
        public override void Init()
        {
            base.Init();
            base.ChoiceSkillList_Add("S_Koakuma_P_7_0");
            //base.MagicBook_List.Add(Skill.TempSkill("S_Koakuma_P_7_0").MySkill.Name);
        }
        public override void KoakumaNamed()
        {
            base.KoakumaNamed();
            base.ChoiceSkillList_Add("S_Koakuma_P_7_1");
            //base.MagicBook_List.Add(Skill.TempSkill("S_Koakuma_P_7_1").MySkill.Name);
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.BuffFind("B_Koakuma_P_4_1"))
                {
                    base.ChoiceSkillList_Add("S_Koakuma_P_7_2");
                    //base.MagicBook_List.Add(Skill.TempSkill("S_Koakuma_P_7_2").MySkill.Name);
                    break;
                }
            }
        }
    }
}