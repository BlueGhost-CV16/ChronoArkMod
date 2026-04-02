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
using NLog.Targets;
namespace Koakuma
{
    /// <summary>
    /// 碑鸣「天琴座镇魂曲」
    /// 放逐目标技能，召唤 1 个「亡灵之书」，并使其以倒计时 2 释放同名技能。
    /// </summary>
    public class S_Koakuma_Knight_P_MagicDevice_2 : Skill_Extended_Koakuma_Knight
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar.MagicPower_Change(-4))
            {
                foreach (BattleChar b in BattleSystem.instance.EnemyList)
                {
                    b.BuffAdd("B_Koakuma_Boss_4", this.BChar);
                    b.BuffAdd("B_Koakuma_Boss_4", this.BChar);
                }
            }
        }
        public override void Koakuma_KnightConcerto()
        {
            base.Koakuma_KnightConcerto();
            foreach (BattleChar b in BattleSystem.instance.EnemyList)
            {
                b.BuffAdd("B_Koakuma_Boss_4", this.BChar);
                b.BuffAdd("B_Koakuma_Boss_4", this.BChar);
            }
        }
    }
}