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
using static BattleTeam;
using BasicMethods;
namespace Koakuma
{
    /// <summary>
    /// 「璀璨的紫翠玉」
    /// 将牌库顶的3个技能置入弃牌库。\n其中每有1个目标的技能，再额外将2个技能置入弃牌库。
    /// </summary>
    public class S_Koakuma_Boss_P_12 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInput(this.Del(Targets));
        }
        IEnumerator Del(List<BattleChar> Targets)
        {
            List<Skill> SkillList = new List<Skill>();
            SkillList.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck?.Take(3));
            foreach (Skill skill in SkillList)
            {
                yield return skill.I_SkillGoToUsedDeck(canExceptBack: true);
            }
            int num = 0;
            //yield return new WaitForSecondsRealtime(0.3f);
            foreach (Skill skill in SkillList)
            {
                if (skill.Master == Targets[0])
                {
                    yield return new WaitForSecondsRealtime(0.3f);
                    List<Skill> SkillList1 = new List<Skill>();
                    SkillList1.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck?.Take(2));
                    foreach (Skill skill1 in SkillList1)
                    {
                        num++;
                        yield return skill1.I_SkillGoToUsedDeck(canExceptBack: true);
                        //skill1.I_SkillGoToUsedDeck(canExceptBack: true);
                    }
                }
            }
            if (num > 0)
            {
                EffectView.TextOutSimple(this.BChar, ModManager.getModInfo("Koakuma").localizationInfo.SyetemLocalizationUpdate("Battle/S_Koakuma_Boss_P_12/Waste").Replace("&a", num.ToString()));
            }
        }
        public void ChoosedSkill_Add(SkillButton Mybutton)
        {
            BattleSystem.instance.AllyTeam.Skills_Deck.Add(Mybutton.Myskill);
        }
    }
}