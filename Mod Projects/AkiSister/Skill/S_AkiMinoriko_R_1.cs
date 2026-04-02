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
    /// 秋符「无常秋日与少女的心」
    /// 如果自身拥有[秋色醉人]，额外施加1层[香气]。
    /// </summary>
    public class S_AkiMinoriko_R_1 : Skill_Extended_Aki//, IP_FirstDrawBefore
    {
        //public void FirstDrawBefore(List<Skill> Skills_Deck)
        //{
        //    foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
        //    {
        //        if (battleChar.Info.KeyData == "AkiSizuha")
        //        {
        //            if (battleChar.Info.SkillDatas.Any((CharInfoSkillData x) => x.SkillInfo.KeyID == "S_AkiSizuha_R_1") ||
        //              battleChar.Info.BasicSkill.SkillInfo.KeyID == "S_AkiSizuha_R_1")
        //            {
        //                Skill skill = Skill.TempSkill("S_Aki_R_1", this.BChar, this.BChar.MyTeam);
        //                Skills_Deck.Insert(Skills_Deck.Count - 1, skill);
        //                break;
        //            }
        //        }
        //    }
        //}
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar.BuffFind("B_AkiMinoriko_R_1_S"))
            {
                foreach (BattleChar battleChar in Targets)
                {
                    battleChar.BuffAdd("B_AkiMinoriko_P_S", this.BChar);
                }
            }
        }
    }
}