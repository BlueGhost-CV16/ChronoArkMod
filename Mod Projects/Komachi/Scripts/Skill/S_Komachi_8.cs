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
namespace Komachi
{
	/// <summary>
	/// 灵符「到处都是的浮游灵」
	/// 向手中置入2张灵符「懒惰而生的浮游灵」。
	/// 距离0-4：额外向手中置入1张灵符「懒惰而生的浮游灵」。
	/// </summary>
    public class S_Komachi_8 : Skill_Extended_Komachi
    {
        public override void Init()
        {
            base.Init();
            base.Distance_Left = 0;
            base.Distance_Right = 4;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Komachi_P_2", this.BChar, this.BChar.MyTeam), true);
            BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Komachi_P_2", this.BChar, this.BChar.MyTeam), true);
            if (base.Distance_Changed)
            {
                BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Komachi_P_3", this.BChar, this.BChar.MyTeam), true);
                //BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Komachi_P_3", this.BChar, this.BChar.MyTeam), true);
            }
        }
    }
}