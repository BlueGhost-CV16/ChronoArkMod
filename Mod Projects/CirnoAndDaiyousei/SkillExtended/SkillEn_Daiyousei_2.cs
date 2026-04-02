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

namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 随机展示弃牌堆中2X个技能，可以从中选择X个技能，将其置于牌库底（X为消耗的费用）。
	/// 1费及以上的技能
	/// </summary>
    public class SkillEn_Daiyousei_2:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (SkillD.UsedApNum > 0)
            {
                CustomMethods.SunkedSkill(this.BChar, SkillD.UsedApNum * 2, SkillD.UsedApNum, null, true);
            }
        }
        public override bool CanSkillEnforce(Skill MainSkill)
        {
            return MainSkill.AP >= 1;
        }
    }
}