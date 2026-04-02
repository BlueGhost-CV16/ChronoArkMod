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
    /// 「悲秋·牧凋人的杏棠花」
    /// 抽取1个技能。
    /// 回合结束时，如果该技能在手中，向随机友军施加1层[秋意]。
    /// </summary>
    public class S_AkiSizuha_Boss_P : Skill_Extended_Aki, IP_TurnEnd
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.instance.AllyTeam.Draw(1);
        }
        public void TurnEnd()
        {
            EX_AkiSizuha_P.DebuffAdd(this.BChar, true);
        }
        public override void DiscardSingle(bool Click)
        {
            base.DiscardSingle(Click);
            if (Click)
            {
                BattleSystem.instance.AllyTeam.Draw(1);
            }
        }
    }
}