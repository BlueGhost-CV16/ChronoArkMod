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
    /// 「磷灰石的怠惰现象」
    /// 优先丢弃目标的1个技能。如果手中不存在可以丢弃的技能，额外施加2层“磷灰石的怠惰现象”。
    /// </summary>
    public class S_Koakuma_Boss_P_4 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            List<Skill> target_skill = new List<Skill>();
            if (BattleSystem.instance.AllyTeam.Skills.Count > 0)
            {
                foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
                {
                    if (skill.Master == Targets[0])
                    {
                        target_skill.Add(skill);
                    }
                }
                if (target_skill.Count > 0)
                {
                    target_skill.Random(this.BChar.GetRandomClass().Main).Delete(true);
                }
                else
                {
                    BattleSystem.instance.AllyTeam.Skills.Random(this.BChar.GetRandomClass().Main).Delete(true);
                }
            }
            else
            {
                this.BChar.BuffAdd("B_Koakuma_Boss_P_4", this.BChar);
                this.BChar.BuffAdd("B_Koakuma_Boss_P_4", this.BChar);
            }
        }
    }
}