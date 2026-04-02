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
	/// 消逝「秋神姐妹的无动于衷」
	/// 同时给予秋穰子[秋日的消亡]增益。
	/// <color=#919191>同时学习凋零「红叶神的默许」与枯萎「谷物神的允诺」后，在战斗开始时置入牌库顶。</color>
	/// </summary>
    public class S_Aki_R_2 : Skill_Extended_Aki
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.Info.KeyData == "AkiMinoriko")
                {
                    battleChar.BuffAdd("B_Aki_R_2_0", this.BChar);
                }
            }
        }
    }
}