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
using Newtonsoft.Json.Linq;
namespace Koakuma
{
    /// <summary>
    /// 碑鸣「天琴座镇魂曲」
    /// 放逐目标技能，召唤 1 个「亡灵之书」，并使其以倒计时 2 释放同名技能。
    /// </summary>
    public class S_Koakuma_Knight_P_FakeMagic_4 : Skill_Extended_Koakuma_Knight, IP_DamageChange
    {
        bool Concerto = false;
        public override bool TargetHit(BattleChar Target)
        {
            return Concerto;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            Concerto = base.Koakuma_Knight_Concerto;
            base.SkillUseSingle(SkillD, Targets);
            this.PlusSkillStat.Penetration = Concerto ? 100f : 0f;
            BattleSystem.DelayInput(this.Del());
        }
        public void ChoosedSkill_Except(SkillButton Mybutton)
        {
            Mybutton.Myskill.Except_Koakuma();
        }
        IEnumerator Del()
        {
            List<Skill> SkillList = new List<Skill>();
            SkillList.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
            if (SkillList.Count > 0)
            {
                yield return BattleSystem.I_OtherSkillSelect(SkillList,
                  new SkillButton.SkillClickDel(this.ChoosedSkill_Except), ScriptLocalization.System_SkillSelect.King_1);
            }
            SkillList.Clear();
            SkillList.AddRange(BattleSystem.instance.AllyTeam.Skills);
            SkillList.Remove(this.MySkill);
            if (SkillList.Count > 0)
            {
                yield return BattleSystem.I_OtherSkillSelect(SkillList,
                  new SkillButton.SkillClickDel(this.ChoosedSkill_Except), ScriptLocalization.System_SkillSelect.King_1);
            }
            SkillList.Clear();
            SkillList.AddRange(BattleSystem.instance.AllyTeam.Skills_UsedDeck);
            SkillList.Remove(this.MySkill);
            if (SkillList.Count > 0)
            {
                yield return BattleSystem.I_OtherSkillSelect(SkillList, 
                  new SkillButton.SkillClickDel(this.ChoosedSkill_Except), ScriptLocalization.System_SkillSelect.King_1);
            }
            SkillList.Clear();
            yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
            yield return new WaitForSecondsRealtime(0.1f);
            SkillList.AddRange(BasicMethods.BV_ExceptDeck.TryGetExcptedSkills());
            List<Skill> ChooseList = new List<Skill>();
            for (int i = 0; i < 3; i++)
            {
                if (SkillList.Count > 0)
                {
                    yield return BattleSystem.I_OtherSkillSelect(SkillList, ChoosedSkill, ScriptLocalization.System_SkillSelect.CreateSkill, back: false);
                }
                void ChoosedSkill(SkillButton skillButton)
                {
                    SkillList.Remove(skillButton.Myskill);
                    ChooseList.Add(skillButton.Myskill);
                }
            }
            yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
            var RandomList = ChooseList.OrderBy(x => this.BChar.GetRandomClass().Main.RandomInt(ChooseList.Count));
            ChooseList.AddRange(RandomList);
            if (ChooseList.Count > 0)
            {
                BattleSystem.instance.AllyTeam.Skills_Deck.Add(ChooseList[0]);
                if (ChooseList.Count > 1)
                {
                    BattleSystem.instance.AllyTeam.Add(ChooseList[1], false);
                    if (ChooseList.Count > 2)
                    {
                        BattleSystem.instance.AllyTeam.Skills_UsedDeck.Add(ChooseList[2]);
                    }
                }
            }
        }
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", ((int)(this.BChar.GetStat.reg * 0.33f)).ToString());
        }
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (Concerto)
            {
                Cri = true;
            }
            return Damage;
        }
    }
}