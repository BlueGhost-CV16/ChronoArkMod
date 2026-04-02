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
    public class S_Koakuma_Knight_P_Sword_3 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInput(this.Del());
            if (this.BChar.MagicPower_Change(-3))
            {
                Skill skill = Skill.TempSkill("S_Koakuma_Knight_P_Sword_3", BChar, BChar.MyTeam);
                Skill_Extended skill_Extended = new Skill_Extended
                {
                    APChange = -2
                };
                skill.ExtendedAdd_Battle(skill_Extended);
                skill.ExtendedAdd_Battle("SE_Koakuma_Except");
                BattleSystem.instance.AllyTeam.Add(skill, true);
            }
        }
        IEnumerator Del()
        {
            List<Skill> SkillList = new List<Skill>();
            SkillList.AddRange(BasicMethods.BV_ExceptDeck.TryGetExcptedSkills());
            SkillList.RemoveAll((Skill x) => x.MySkill.Rare);
            if (SkillList.Count > 0)
            {
                yield return BattleSystem.I_OtherSkillSelect(SkillList, ChoosedSkill, CustomMethods.KoakumaLanguage("Battle/SkillSelect/Used_Deck_Add"), back: true);
                yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
                void ChoosedSkill(SkillButton skillButton)
                {
                    BasicMethods.BV_ExceptDeck.RemoveSkill(skillButton.Myskill);
                    BattleSystem.instance.AllyTeam.Skills_UsedDeck.Add(skillButton.Myskill);
                }
            }
        }
    }
}