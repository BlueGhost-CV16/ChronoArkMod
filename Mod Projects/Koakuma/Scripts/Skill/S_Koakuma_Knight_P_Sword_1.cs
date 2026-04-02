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
namespace Koakuma
{
    /// <summary>
    /// 碑鸣「天琴座镇魂曲」
    /// 放逐目标技能，召唤 1 个「亡灵之书」，并使其以倒计时 2 释放同名技能。
    /// </summary>
    public class S_Koakuma_Knight_P_Sword_1 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        //public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        //{
        //    base.SkillUseSingle(SkillD, Targets);
        //}
        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            base.AttackEffectSingle(hit, SP, DMG, Heal);
            if (this.BChar.MagicPower_Check(2) && this.BChar.Info.KeyData != "Koakuma_GhostBook_Ally" && !hit.IsDead)
            {
                bool magic_change = false;
                foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
                {
                    if (battleChar.Info.KeyData == "Koakuma_GhostBook_Ally")
                    {
                        magic_change = true;
                        Skill skill = Skill.TempSkill("S_Koakuma_Knight_P_Sword_1", battleChar, battleChar.MyTeam);
                        //battleChar.ParticleOut(skill, hit);
                        BattleSystem.DelayInputAfter(BattleSystem.instance.ForceAction(skill, hit, false, false, true));
                    }
                }
                if (magic_change)
                {
                    this.BChar.MagicPower_Change(-2);
                }
            }
        }
    }
}