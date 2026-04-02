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
using Spine;
namespace Koakuma
{
    /// <summary>
    /// 碑鸣「天琴座镇魂曲」
    /// 放逐目标技能，召唤 1 个「亡灵之书」，并使其以倒计时 2 释放同名技能。
    /// </summary>
    public class S_Koakuma_Knight_P_MagicCard_3 : Skill_Extended, IP_SkillSelfExcept
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                Skill skill1 = Skill.TempSkill("S_Koakuma_GhostBook_Ally_P", battleChar, battleChar.MyTeam);
                skill1.Counting = 2;
                BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(battleChar, skill1, Quick: true, UseButton: false));
                //battleChar.ParticleOut(skill1, battleChar);
            }
            BattleSystem.instance.AllyTeam.Draw();
        }
        public bool SelfExcept(SkillLocation skillLoaction)
        {
            BattleSystem.instance.AllyTeam.Draw();
            return true;
        }
    }
}