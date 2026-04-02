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
    /// 「紫翠玉之书」
    /// 随机展示弃牌库3个技能，选择其中1个抽入手牌，并将剩余的技能洗入抽牌库。
    /// </summary>
    public class S_Koakuma_P_12_0 : Skill_Extended_SelectBook
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInput(this.Del(this.BChar));
        }
        IEnumerator Del(BattleChar MainChar)
        {
            List<Skill> SkillList = new List<Skill>();
            SkillList.AddRange(BattleSystem.instance.AllyTeam.Skills_UsedDeck);
            //SkillList.RemoveAll((Skill x) => x.Master != MainChar || x.MySkill.KeyID == "S_Koakuma_P_8");
            if (SkillList.Count > 0)
            {
                List<Skill> ChooseSkillList = new List<Skill>();
                int count = SkillList.Count > 3 ? 3 : SkillList.Count;
                var RandomList = SkillList.OrderBy(x => MainChar.GetRandomClass().Main.RandomInt(SkillList.Count)).Take(count);
                ChooseSkillList.AddRange(RandomList);
                yield return BattleSystem.I_OtherSkillSelect(ChooseSkillList, ChoosedSkill, ScriptLocalization.System_SkillSelect.DrawSkill, back: false);
                yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
                if (ChooseSkillList.Count > 0)
                {
                    foreach (var skill in ChooseSkillList)
                    {
                        yield return BattleSystem.instance.AllyTeam._UsedDeckToDeck(skill);
                    }
                }
                void ChoosedSkill(SkillButton skillButton)
                {
                    //BasicMethods.BV_ExceptDeck.RemoveSkill(skillButton.Myskill);
                    BattleSystem.instance.AllyTeam.ForceDraw(skillButton.Myskill);
                    ChooseSkillList.Remove(skillButton.Myskill);
                    //Add(skillButton.Myskill, true);
                }
            }
        }
    }
}