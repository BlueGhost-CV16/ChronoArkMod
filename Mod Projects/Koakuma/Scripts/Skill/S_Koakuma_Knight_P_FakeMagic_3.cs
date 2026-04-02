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
using static CharacterDocument;
namespace Koakuma
{
    /// <summary>
    /// 碑鸣「天琴座镇魂曲」
    /// 放逐目标技能，召唤 1 个「亡灵之书」，并使其以倒计时 2 释放同名技能。
    /// </summary>
    public class S_Koakuma_Knight_P_FakeMagic_3 : Skill_Extended_Koakuma_Knight, IP_SkillUseHand_Team
    {
        public bool CanUse = false;
        public void SkillCheck()
        {
            CanUse = false;
            if (BattleSystem.instance.AllyTeam.Skills.Count > 0)
            {
                foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
                {
                    if (skill != this.MySkill)
                    {
                        CanUse = true;
                        break;
                    }
                }
            }
        }
        public override void HandInit()
        {
            base.HandInit();
            SkillCheck();
        }
        public void SKillUseHand_Team(Skill skill)
        {
            SkillCheck();
        }
        public override bool Terms()
        {
            return base.Terms() && CanUse;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            List<Skill> SkillList = new List<Skill>();
            SkillList.AddRange(BattleSystem.instance.AllyTeam.Skills);
            SkillList.Remove(this.MySkill);
            if (SkillList.Count > 0)
            {
                BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(SkillList,
                  new SkillButton.SkillClickDel(this.ChoosedSkill_Except), ScriptLocalization.System_SkillSelect.King_1));
            }
            foreach (BattleChar battleChar in Targets)
            {
                List<Buff> AllBuffs = new List<Buff>();
                List<Buff> Buffs = new List<Buff>();
                AllBuffs.AddRange(battleChar.GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, true));
                if (!base.Koakuma_Knight_Concerto && AllBuffs.Count >= 2)
                {
                    var RandomList = AllBuffs.OrderBy(x => this.BChar.GetRandomClass().Main.RandomInt(AllBuffs.Count)).Take(2).ToArray();
                    Buffs.AddRange(RandomList);
                }
                else
                {
                    Buffs.AddRange(AllBuffs);
                }
                foreach (Buff b in Buffs)
                {
                    b.SelfDestroy();
                    battleChar.BuffAdd("B_Koakuma_Barrier", this.BChar).BarrierHP += (int)(this.BChar.GetStat.reg * 0.33);
                }
            }
        }
        public void ChoosedSkill_Except(SkillButton Mybutton)
        {
            Mybutton.Myskill.Except_Koakuma();
        }
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", ((int)(this.BChar.GetStat.reg * 0.33f)).ToString());
        }
    }
}