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
    /// 魔力烧灼
    /// 每次行动后，使&a获得1点<color=#ED8B9A>魔力</color>。
    /// </summary>
    public class B_Koakuma_Knight_P_FakeMagic_2 : Buff
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SelfdestroyPlus()
        {
            base.SelfdestroyPlus();
            BattleSystem.DelayInput(this.Del());
        }
        IEnumerator Del()
        {
            List<Skill> SkillList = new List<Skill>();
            SkillList.AddRange(BasicMethods.BV_ExceptDeck.TryGetExcptedSkills().FindAll((Skill a) => a.Master == this.BChar));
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