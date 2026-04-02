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
using NLog.Targets;
namespace Koakuma
{
    /// <summary>
    /// 碑鸣「天琴座镇魂曲」
    /// 放逐目标技能，召唤 1 个「亡灵之书」，并使其以倒计时 2 释放同名技能。
    /// </summary>
    public class S_Koakuma_Knight_P_FakeMagic_2 : Skill_Extended_Koakuma_Knight
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            int num = 0;
            foreach (BattleChar battleChar in Targets)
            {
                List<Skill> SkillList = new List<Skill>();
                SkillList.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck.FindAll((Skill a) => a.Master == battleChar));
                if (SkillList.Count <= 0)
                {
                    SkillList.AddRange(BattleSystem.instance.AllyTeam.Skills_UsedDeck.FindAll((Skill a) => a.Master == battleChar));
                    if (SkillList.Count <= 0)
                    {
                        SkillList.AddRange(BattleSystem.instance.AllyTeam.Skills.FindAll((Skill a) => a.Master == battleChar));
                    }
                }
                if (SkillList.Count > 0)
                {
                    num++;
                    SkillList.Random<Skill>(this.BChar.GetRandomClass().Main).Except_Koakuma();
                }
                if (battleChar.Info.KeyData == "Koakuma_GhostBook_Ally")
                {
                    foreach (BattleChar battleChar1 in BattleSystem.instance.AllyTeam.AliveChars.FindAll((BattleChar a) => a.Info.KeyData != "Koakuma_GhostBook_Ally"))
                    {
                        foreach (Buff buff in battleChar.GetBuffs(BattleChar.GETBUFFTYPE.BUFF, true))
                        {
                            for (int i = 0; i < buff.StackNum; i++)
                            {
                                battleChar1.BuffAdd(buff.BuffData.Key, buff.Usestate_L);
                            }
                        }
                    }
                }
            }
            if (num >= 4)
            {
                AllySummon.NewGhostBook(this.BChar);
            }
            base.SkillUseSingle(SkillD, Targets);
        }
        public override void Koakuma_KnightConcerto()
        {
            base.Koakuma_KnightConcerto();
            BattleSystem.instance.AllyTeam.AP++;
            //BattleSystem.instance.AllyTeam.Draw();
            //BattleSystem.DelayInput(this.Del());
        }
        //IEnumerator Del()
        //{
        //    foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
        //    {
        //        Skill skill1 = Skill.TempSkill("S_Koakuma_GhostBook_Ally_P", battleChar, battleChar.MyTeam);
        //        skill1.Counting = 2;
        //        BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(battleChar, skill1, Quick: true, UseButton: false));
        //        //battleChar.ParticleOut(skill1, battleChar);
        //    }
        //    BattleSystem.instance.AllyTeam.Draw();
        //    yield return null;
        //}
    }
}