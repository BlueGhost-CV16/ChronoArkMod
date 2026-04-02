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
	/// 契约「司书契约」
	/// 战斗开始时置顶。
	/// 放逐指向的技能，优先抽取指向的技能的拥有者的1个技能。
	/// 将1本「青金石之书」置入手中。
	/// </summary>
    public class S_Koakuma_R_P_1:Skill_Extended
    {
        public override void BattleStartDeck(List<Skill> Skills_Deck)
        {
            base.BattleStartDeck(Skills_Deck);
            Skills_Deck.Remove(this.MySkill);
            Skills_Deck.Insert(0, this.MySkill);
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override bool Terms()
        {
            return base.Terms() && this.MyChar.KeyData == "Koakuma";
        }
        public override bool SkillTargetSelectExcept(Skill ExceptSkill)
        {
            return ExceptSkill.Master.IsLucyNoC || base.SkillTargetSelectExcept(ExceptSkill);
        }
        public override void SkillTargetSingle(List<Skill> Targets)
        {
            base.SkillTargetSingle(Targets);
            Targets[0]?.Except_Koakuma();
            BattleSystem.instance.AllyTeam.CharacterDraw(Targets[0].Master);
            BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Koakuma_P_R", this.BChar, this.BChar.MyTeam), true);
        }
    }
}