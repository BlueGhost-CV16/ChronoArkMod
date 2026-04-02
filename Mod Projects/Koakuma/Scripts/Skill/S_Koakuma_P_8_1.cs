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
using Spine;
namespace Koakuma
{
    /// <summary>
    /// 「白珍珠的泡沫爱慕」
    /// 从放逐牌库中，随机展示指向友军的四个技能（不足则向放逐牌库中生成指向友军的、随机的专属技能直到满足，不包括「白珍珠之书」），选择其中两个拿回手中，然后放逐指向的技能。
    /// </summary>
    public class S_Koakuma_P_8_1 : Skill_Extended_SelectBook
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInput(this.Del(Targets[0]));
        }
        IEnumerator Del(BattleChar MainChar)
        {
            List<Skill> SkillList = new List<Skill>();
            SkillList.AddRange(BasicMethods.BV_ExceptDeck.TryGetExcptedSkills());
            SkillList.RemoveAll((Skill x) => x.Master != MainChar || x.MySkill.KeyID == "S_Koakuma_P_8");
            List<Skill> AllSkills = new List<Skill>();
            if (SkillList.Count > 4)
            {
                int count = SkillList.Count > 4 ? 4 : SkillList.Count;
                var RandomList = SkillList.OrderBy(x => MainChar.GetRandomClass().Main.RandomInt(SkillList.Count)).Take(count);
                AllSkills.AddRange(RandomList);
            }
            else
            {
                while (SkillList.Count < 4)
                {
                    Skill skill = MainChar.GetSkill_Koakuma().Random(MainChar.GetRandomClass().Main);
                    SkillList.Add(skill);
                    BasicMethods.BV_ExceptDeck.AddSkill(skill);
                }
                AllSkills.AddRange(SkillList);
            }
            List<Skill> ChooseSkillList = new List<Skill>();
            for (int i = 0; i < 2; i++)
            {
                yield return BattleSystem.I_OtherSkillSelect(AllSkills, ChoosedSkill, ScriptLocalization.System_SkillSelect.CreateSkill, back: false);
                yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
                void ChoosedSkill(SkillButton skillButton)
                {
                    AllSkills.Remove(skillButton.Myskill);
                    BasicMethods.BV_ExceptDeck.RemoveSkill(skillButton.Myskill);
                    BattleSystem.instance.AllyTeam.Add(skillButton.Myskill, true);
                }
            }
        }
    }
}