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
    /// 「璀璨的紫翠玉」
    /// 随机展示弃牌库3个技能，选择其中1个抽入手牌，并将剩余的技能洗入抽牌库。
    /// </summary>
    public class S_Koakuma_P_12_1 : Skill_Extended_SelectBook
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInput(this.Del(Targets[0]));
        }
        IEnumerator Del(BattleChar MainChar)
        {
            List<Skill> SkillList = new List<Skill>();
            SkillList.AddRange(BattleSystem.instance.AllyTeam.Skills_UsedDeck);
            SkillList.RemoveAll((Skill x) => x.Master != MainChar);
            if (SkillList.Count < 5)
            {
                List<Skill> list2 = new List<Skill>();
                list2.AddRange(BattleSystem.instance.AllyTeam.Skills_UsedDeck);
                list2.RemoveAll((Skill x) => x.Master == MainChar);
                while (SkillList.Count < 5 && list2.Count > 0)
                {
                    Skill skill = list2.Random(MainChar.GetRandomClass().Main);
                    SkillList.Add(skill);
                    list2.Remove(skill);
                }
            }
            if (SkillList.Count > 0)
            {
                List<Skill> ChooseSkillList = new List<Skill>();
                int count = SkillList.Count > 5 ? 5 : SkillList.Count;
                var RandomList = SkillList.OrderBy(x => MainChar.GetRandomClass().Main.RandomInt(SkillList.Count)).Take(count);
                ChooseSkillList.AddRange(RandomList);
                foreach (var skill in ChooseSkillList)
                {
                    yield return BattleSystem.instance.AllyTeam._UsedDeckToDeck(skill);
                }
                //yield return BattleSystem.I_OtherSkillSelect(ChooseSkillList, ChoosedSkill, ScriptLocalization.System_SkillSelect.CreateSkill, back: false);
                //yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
                //if (ChooseSkillList.Count > 0)
                //{
                //    foreach (var skill in ChooseSkillList)
                //    {
                //        yield return BattleSystem.instance.AllyTeam._UsedDeckToDeck(skill);
                //    }
                //}
                //void ChoosedSkill(SkillButton skillButton)
                //{
                //    //BasicMethods.BV_ExceptDeck.RemoveSkill(skillButton.Myskill);
                //    BattleSystem.instance.AllyTeam.ForceDraw(skillButton.Myskill);
                //    ChooseSkillList.Remove(skillButton.Myskill);
                //    //Add(skillButton.Myskill, true);
                //}
            }
            BattleSystem.instance.AllyTeam.CharacterDraw(MainChar);
            BattleSystem.instance.AllyTeam.CharacterDraw(MainChar);
        }
    }
}