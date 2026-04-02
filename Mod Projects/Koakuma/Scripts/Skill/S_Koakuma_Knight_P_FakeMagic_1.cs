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
using BasicMethods;
namespace Koakuma
{
    /// <summary>
    /// 碑鸣「天琴座镇魂曲」
    /// 放逐目标技能，召唤 1 个「亡灵之书」，并使其以倒计时 2 释放同名技能。
    /// </summary>
    public class S_Koakuma_Knight_P_FakeMagic_1 : Skill_Extended_Koakuma_Knight
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
        }
        public override void Koakuma_KnightConcerto()
        {
            base.Koakuma_KnightConcerto();
            //if (this.BChar.MyTeam.AP >= 1)
            //{
            //    this.BChar.MyTeam.AP--;
                AllySummon.NewGhostBook(this.BChar);
            //}
        }
    }
}