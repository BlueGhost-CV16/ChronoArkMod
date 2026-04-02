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
    public class S_Koakuma_Knight_P_Sword_4 : Skill_Extended, IP_SkillSelfExcept
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar.MagicPower_Change(-4))
            {
                BattleSystem.DelayInput(this.Del());
                //this.BChar.ParticleOut(skill, Targets);
            }
            else
            {
                this.MySkill.Except_Koakuma();
            }
        }
        IEnumerator Del()
        {
            List<Skill> SkillList = new List<Skill>();
            SkillList.AddRange(BasicMethods.BV_ExceptDeck.TryGetExcptedSkills());
            SkillList.RemoveAll((Skill x) => x.MySkill.Rare || x.Master == BattleSystem.instance.AllyTeam.LucyChar);
            if (SkillList.Count > 0)
            {
                yield return BattleSystem.I_OtherSkillSelect(SkillList, ChoosedSkill, ScriptLocalization.System_SkillSelect.CreateSkill, back: true);
                yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
                void ChoosedSkill(SkillButton skillButton)
                {
                    BasicMethods.BV_ExceptDeck.RemoveSkill(skillButton.Myskill);
                    BattleSystem.instance.AllyTeam.Add(skillButton.Myskill, true);
                }
            }
        }
        public bool SelfExcept(SkillLocation skillLoaction)
        {
            if (!this.MySkill.IsEthereal())
            {
                BattleSystem.DelayInput(this.Draw());
            }
            return true;
        }
        public IEnumerator Draw()
        {
            Skill targetskill = BV_ExceptDeck.TryGetExcptedSkills().Find((Skill a) => a.CharinfoSkilldata == this.MySkill.CharinfoSkilldata);
            if (targetskill != null && !this.MySkill.Master.IsDead)
            {
                BV_ExceptDeck.RemoveSkill(targetskill);
                Skill skill = Skill.TempSkill("S_Koakuma_Knight_P_Sword_5", this.BChar, this.BChar.MyTeam);
                BattleSystem.instance.AllyTeam.Skills_UsedDeck.Add(skill);
            }
            yield return null;
            yield break;
        }
    }
}