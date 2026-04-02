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
    public class S_Koakuma_Knight_P_MagicDevice_4 : Skill_Extended_Koakuma_Knight
    {
        bool Magic = false;
        bool Concerto = false;
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            Concerto = base.Koakuma_Knight_Concerto;
            Magic = this.BChar.MagicPower_Change(-4);
            base.SkillUseSingle(SkillD, Targets);
            BattleChar battleChar = Targets[0];
            Targets.AddRange(Targets_Add(Targets));
            Targets.Remove(battleChar);
        }
        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            base.AttackEffectSingle(hit, SP, DMG, Heal);
            if (Magic)
            {
                Skill skill = Skill.TempSkill("S_Koakuma_Knight_P_MagicDevice_4", this.BChar, this.BChar.MyTeam);
                this.BChar.ParticleOut(skill, Targets_Add(hit));
            }
            if (Concerto)
            {
                Skill skill = Skill.TempSkill("S_Koakuma_Knight_P_MagicDevice_4", this.BChar, this.BChar.MyTeam);
                this.BChar.ParticleOut(skill, Targets_Add(hit));
            }
        }
        List<BattleChar> Targets_Add(List<BattleChar> Targets)
        {
            int num = 0;
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.Info.KeyData == "Koakuma_GhostBook_Ally")
                {
                    num++;
                }
            }
            if (num > 0)
            {
                List<BattleChar> AllTargets = BattleSystem.instance.EnemyTeam.AliveChars;
                AllTargets.RemoveAll((BattleChar a) => Targets.Contains(a));
                int count = AllTargets.Count > num ? num : AllTargets.Count;
                var RandomList = AllTargets.OrderBy(x => this.BChar.GetRandomClass().Main.RandomInt(AllTargets.Count)).Take(count);
                Targets.AddRange(RandomList);
            }
            return Targets;
        }
        List<BattleChar> Targets_Add(BattleChar Target)
        {
            List<BattleChar> Targets = new List<BattleChar>
            {
                Target
            };
            return Targets_Add(Targets);
        }
    }
}