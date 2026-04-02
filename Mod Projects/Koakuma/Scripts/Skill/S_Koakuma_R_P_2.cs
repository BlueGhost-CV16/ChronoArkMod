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
    /// 契约「使魔与魔女」
    /// 战斗开始时置于牌库顶。
    /// 放逐指向的技能，优先抽取指向的技能的拥有者的一个技能。给予放逐技能的拥有者[魔女契约]增益。
    /// 如果放逐的技能的拥有者为自身，则只给予自身[使魔契约]增益。
    /// </summary>
    public class S_Koakuma_R_P_2 : Skill_Extended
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
            return (ExceptSkill.Master.Info.KeyData != "Patchouli" && ExceptSkill.Master.Info.KeyData != "PatchouliKnowledge") || base.SkillTargetSelectExcept(ExceptSkill);
        }
        public override void SkillTargetSingle(List<Skill> Targets)
        {
            base.SkillTargetSingle(Targets);
            Targets[0]?.Except_Koakuma();
            BattleSystem.instance.AllyTeam.CharacterDraw(Targets[0].Master);
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                battleChar.BuffRemove("B_Koakuma_R_P_0_1", true);
            }
            if (Targets[0].Master != this.BChar)
            {
                Targets[0].Master.BuffAdd("B_Koakuma_R_P_0_1", this.BChar);
            }
            BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Koakuma_P_R", this.BChar, this.BChar.MyTeam), true);
        }
    }
}