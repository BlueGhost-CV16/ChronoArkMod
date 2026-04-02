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
	/// 凋落「红叶神的默许」
	/// 如果自身拥有[红叶神的默许]，额外施加1层[凋零]。
	/// </summary>
    public class S_AkiSizuha_R_2 : Skill_Extended_Aki//, IP_FirstDrawBefore
    {
        //public void FirstDrawBefore(List<Skill> Skills_Deck)
        //{
        //    foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
        //    {
        //        if (battleChar.Info.KeyData == "AkiMinoriko")
        //        {
        //            if (battleChar.Info.SkillDatas.Any((CharInfoSkillData x) => x.SkillInfo.KeyID == "S_AkiMinoriko_R_2") ||
        //              battleChar.Info.BasicSkill.SkillInfo.KeyID == "S_AkiMinoriko_R_2")
        //            {
        //                Skill skill = Skill.TempSkill("S_Aki_R_2", this.BChar, this.BChar.MyTeam);
        //                Skills_Deck.Insert(0, skill);
        //                break;
        //            }
        //        }
        //    }
        //}
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar.BuffFind("B_AkiSizuha_R_2_S"))
            {
                foreach (BattleChar battleChar in Targets)
                {
                    battleChar.BuffAdd("B_AkiSizuha_P_T", this.BChar);
                }
            }
        }
    }
}