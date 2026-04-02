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
	/// 丰符「Otoshi Harvester」
	/// 如果目标已经拥有了[霉变]，不再施加[霉变]。
	/// 命中后，手牌中每有一个技能拥有「番薯标记」，向目标施加1层[枯萎]。
	/// </summary>
    public class S_AkiMinoriko_8 : Skill_Extended_Aki
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (Targets[0].BuffFind("B_AkiMinoriko_8_T"))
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
                BuffData = new GDEBuffData("B_AkiMinoriko_8_T")
            };
            TargetBuff.Add(buffTag);
            int num = 0;
            for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
            {
                if (EX_AkiMinoriko_P.PotatoCheck(BattleSystem.instance.AllyTeam.Skills[i]))
                {
                    num++;
                }
            }
            for (int i = 0; i < num; i++)
            {
                hit.BuffAdd("B_AkiMinoriko_P_T", this.BChar);
            }
            yield return null;
        }
    }
}