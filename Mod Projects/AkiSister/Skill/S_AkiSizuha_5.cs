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
using NLog.Targets;
namespace AkiSister
{
	/// <summary>
	/// 秋符「Fall in Blast」
	/// 命中后，手牌中每有一个技能拥有「红叶标记」，额外向目标施加1层[凋零]。
	/// </summary>
    public class S_AkiSizuha_5 : Skill_Extended_Aki
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (Targets[0].BuffFind("B_AkiSizuha_5_T"))
            {
                MySkill.MySkill.Effect_Target.Buffs.Clear();
                TargetBuff.Clear();
            }
        }
        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            base.AttackEffectSingle(hit, SP, DMG, Heal);
            BattleSystem.DelayInput(this.Del(hit));
        }
        private IEnumerator Del(BattleChar hit)
        {
            BuffTag buffTag = new BuffTag
            {
                User = this.BChar,
                PlusTagPer = 20,
                BuffData = new GDEBuffData("B_AkiSizuha_5_T")
            };
            TargetBuff.Add(buffTag);
            //MySkill.MySkill.Effect_Target.Buffs.Add(new GDEBuffData("B_AkiSizuha_5_T"));
            int num = 0;
            for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
            {
                if (EX_AkiSizuha_P.LeafCheck(BattleSystem.instance.AllyTeam.Skills[i]))
                {
                    num++;
                }
            }
            for (int i = 0; i < num; i++)
            {
                hit.BuffAdd("B_AkiSizuha_P_T", this.BChar);
            }
            yield return null;
        }
    }
}