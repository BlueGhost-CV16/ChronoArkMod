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
namespace AkiSister
{
	/// <summary>
	/// 金秋「秋神姐妹的共舞」
	/// 放逐牌库、手牌、弃牌库中所有带有放逐的技能。随后，依据放逐的技能的数量：
	/// 1.抽取X个技能（不会超过手牌上限）。
	/// 2.恢复X点法力值（不会超过法力值上限）。
	/// 3.生成X*4点的防护墙。
	/// 4.超额治疗所有友军X点生命值。
	/// （X为放逐的技能的数量）
	/// </summary>
    public class S_Aki_R_3 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            List<Skill> list = new List<Skill>();
            List<Skill> list2 = new List<Skill>();
            list.AddRange(BattleSystem.instance.AllyTeam.Skills);
            list.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
            list.AddRange(BattleSystem.instance.AllyTeam.Skills_UsedDeck);
            foreach (Skill skill in list)
            {
                if (skill.isExcept)
                {
                    list2.Add(skill);
                }
            }
            Debug.Log(list2.Count);
            foreach (Skill skill2 in list2)
            {
                if (BattleSystem.instance.AllyTeam.Skills_Deck.Contains(skill2))
                {
                    BattleSystem.instance.AllyTeam.Skills_Deck.Remove(skill2);
                }
                if (BattleSystem.instance.AllyTeam.Skills_UsedDeck.Contains(skill2))
                {
                    BattleSystem.instance.AllyTeam.Skills_UsedDeck.Remove(skill2);
                }
                if (BattleSystem.instance.AllyTeam.Skills.Contains(skill2))
                {
                    skill2.Except();
                }
            }
            BattleSystem.DelayInput(this.Del(list2.Count));
        }
        public IEnumerator Del(int num)
        {
            int num2 = BasicMethods.CustomMethods.GetNowHandSkillMaxNum() - BattleSystem.instance.AllyTeam.Skills.Count;
            BattleSystem.instance.AllyTeam.Draw(num >= num2 ? num2 : num);
            int num3 = BattleSystem.instance.AllyTeam.MAXAP - BattleSystem.instance.AllyTeam.AP;
            BattleSystem.instance.AllyTeam.AP += num >= num3 ? num3 : num;
            this.BChar.MyTeam.partybarrier.BarrierHP += num * 4;
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                battleChar.Heal(this.BChar, num, this.BChar.GetCri(battleChar), true);
            }
            yield return null;
        }
    }
}