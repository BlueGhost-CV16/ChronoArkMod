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
	/// 秋符「秋叶的连契」
	/// 随机为2个手中的技能添加「红叶标记」。
	/// </summary>
    public class S_AkiSizuha_2 : Skill_Extended_Aki
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            List<Skill> list = new List<Skill>();
            for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
            {
                if (!EX_AkiSizuha_P.LeafCheck(BattleSystem.instance.AllyTeam.Skills[i]))
                {
                    list.Add(BattleSystem.instance.AllyTeam.Skills[i]);
                }
            }
            if (list.Count > 1)
            {
                Skill skill1 = list.Random(this.BChar.GetRandomClass().Main);
                list.Remove(skill1);
                Skill skill2 = list.Random(this.BChar.GetRandomClass().Main);
                EX_AkiSizuha_P.LeafAdd(skill1);
                EX_AkiSizuha_P.LeafAdd(skill2);
                //skill1.ExtendedAdd("SE_AkiSizuha_P");
                //skill2.ExtendedAdd("SE_AkiSizuha_P");
            }
            else if (list.Count > 0)
            {
                EX_AkiSizuha_P.LeafAdd(list[0]);
            }
            foreach (BattleChar BattleChar in BattleSystem.instance.AllyList)
            {
                if (BattleChar != this.BChar)
                {
                    BattleChar.BuffAdd("B_AkiSizuha_P_S", this.BChar);
                }
            }
        }
    }
}