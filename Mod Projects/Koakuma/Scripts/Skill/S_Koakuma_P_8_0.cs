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
    /// 「白珍珠之书」
    /// 从放逐牌库中，随机展示指向友军的三个技能（不足则少展示，没有则不生效，不包括「白珍珠之书」），选择其中一个拿回手中。
    /// </summary>
    public class S_Koakuma_P_8_0 : Skill_Extended_SelectBook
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
            SkillList.RemoveAll((Skill x) => x.Master != MainChar || x.MySkill.KeyID == "S_Koakuma_P_8" || x.MySkill.Rare);
            if (SkillList.Count > 0)
            {
                List<Skill> ChooseSkillList = new List<Skill>();
                int count = SkillList.Count > 3 ? 3 : SkillList.Count;
                var RandomList = SkillList.OrderBy(x => MainChar.GetRandomClass().Main.RandomInt(SkillList.Count)).Take(count);
                ChooseSkillList.AddRange(RandomList);
                yield return BattleSystem.I_OtherSkillSelect(ChooseSkillList, ChoosedSkill, ScriptLocalization.System_SkillSelect.CreateSkill, back: false);
                yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
                void ChoosedSkill(SkillButton skillButton)
                {
                    BasicMethods.BV_ExceptDeck.RemoveSkill(skillButton.Myskill);
                    BattleSystem.instance.AllyTeam.Add(skillButton.Myskill, true);
                }
            }
        }
    }
}