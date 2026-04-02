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
	/// 叶符「一叶知秋」
	/// 为指向的技能添加「红叶标记」并额外获得1层[秋意]。
	/// 若指向的技能已经拥有了「红叶标记」，将其弃置并向手中置入1张「牧凋人的杏棠花」。
	/// </summary>
    public class S_AkiSizuha_6 : Skill_Extended_Aki
    {
        public override void SkillTargetSingle(List<Skill> Targets)
		{
            EX_AkiSizuha_P.FlowerAdd(BChar);
            if (!EX_AkiSizuha_P.LeafCheck(Targets[0]))
			{
                EX_AkiSizuha_P.LeafAdd(Targets[0]);
				this.BChar.BuffAdd("B_AkiSizuha_P_S", this.BChar);
            }
            else
            {
                Targets[0].Delete();
                EX_AkiSizuha_P.FlowerAdd(BChar);
                //Skill skill = Skill.TempSkill("S_AkiSizuha_P", this.BChar, this.BChar.MyTeam);
                //this.BChar.MyTeam.Skills.Add(skill);
            }
        }
    }
}