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
	/// 实符「Warm Color Harvest」
	/// 向手中置入1张「收实者的梨樱草」。
	/// 若指向的技能未拥有「红叶标记」，向其添加「红叶标记」并额外获得1层[秋意]。
	/// 若指向的技能已经拥有了「红叶标记」，将其弃置并额外向手中置入1张「牧凋人的杏棠花」。
	/// </summary>
    public class S_AkiMinoriko_6 : Skill_Extended_Aki
    {
        public override void SkillTargetSingle(List<Skill> Targets)
        {
            EX_AkiMinoriko_P.FlowerAdd(BChar);
            if (!EX_AkiMinoriko_P.PotatoCheck(Targets[0]))
            {
                EX_AkiMinoriko_P.PotatoAdd(Targets[0]);
                this.BChar.BuffAdd("B_AkiMinoriko_P_S", this.BChar);
                //Targets[0].Master.BuffAdd("B_AkiMinoriko_P_S", this.BChar);
            }
            else
            {
                Targets[0].Delete();
                EX_AkiMinoriko_P.FlowerAdd(BChar);
                //Skill skill = Skill.TempSkill("S_AkiMinoriko_P", this.BChar, this.BChar.MyTeam);
                //this.BChar.MyTeam.Skills.Add(skill);
            }
        }
    }
}