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
	/// 书符「魔法书重读」
	/// 进行1次阅读。
	/// 解读：使用后，从放逐牌库中，将1张拥有者为自己的非稀有技能拿回手中。
	/// </summary>
    public class S_Koakuma_2 : Skill_Extended_Koakuma
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInput(CustomMethods.MagicBook_Collect(this.BChar));
            if (base.Koakuma_Readed)
            {
                BattleSystem.DelayInput(this.Del(this.BChar));
            }
        }
        IEnumerator Del(BattleChar MainChar)
        {
            List<Skill> SkillList = new List<Skill>();
            SkillList.AddRange(BasicMethods.BV_ExceptDeck.TryGetExcptedSkills());
            SkillList.RemoveAll((Skill x) => x.Master != MainChar || x.MySkill.Rare);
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