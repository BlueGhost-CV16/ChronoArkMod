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
    public class S_Koakuma_Knight_P_Sword_0 : Skill_Extended_Koakuma_Knight
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            List<Skill> SkillList = new List<Skill>();
            for (int i = 1; i < 6; i++)
            {
                Skill Skill = Skill.TempSkill("S_Koakuma_Knight_P_Sword_" + i, this.BChar, this.BChar.MyTeam);
                Skill.ExtendedAdd_Battle("SE_Koakuma_Ethereal");
                SkillList.Add(Skill);
            }
            if (base.Koakuma_Knight_Concerto)
            {
                List<Skill> AllSkills = new List<Skill>();
                var RandomList = SkillList.OrderBy(x => this.BChar.GetRandomClass().Main.RandomInt(SkillList.Count)).Take(3);
                AllSkills.AddRange(RandomList);
                BattleSystem.DelayInput(this.Del(AllSkills));
            }
            else
            {
                BattleSystem.instance.AllyTeam.Add(SkillList.Random(this.BChar.GetRandomClass().Main), true);
            }
            base.SkillUseSingle(SkillD, Targets);
        }
        IEnumerator Del(List<Skill> SkillList)
        {
            yield return BattleSystem.I_OtherSkillSelect(SkillList, ChoosedSkill, ScriptLocalization.System_SkillSelect.CreateSkill, back: false);
            yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
            void ChoosedSkill(SkillButton skillButton)
            {
                BattleSystem.instance.AllyTeam.Add(skillButton.Myskill, true);
            }
        }
        //public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        //{
        //    base.SkillUseSingle(SkillD, Targets);
        //    bool magic = this.BChar.MagicPower_Change(-4);
        //    foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
        //    {
        //        this.BChar.MyTeam.BasicSkillRefill(battleChar, battleChar.BattleBasicskillRefill);
        //        this.BChar.MyTeam.BasicSkillRefill(battleChar, battleChar.BattleBasicskillRefill);
        //        if (magic)
        //        {
        //            battleChar.BuffAdd("B_Koakuma_Knight_1", this.BChar);
        //        }
        //    }
        //}
    }
}