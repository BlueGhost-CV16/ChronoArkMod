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
namespace Koakuma
{
	/// <summary>
	/// 「谜之魔法书」
	/// 生成1本随机的魔法书。
	/// 解读：放逐该技能，随机展示3本魔法书，选择其中1本生成。
	/// </summary>
    public class S_Koakuma_GhostBook_Ally_P : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            CustomMethods.MagicBook_Skill_Init(this.BChar);
            BattleSystem.instance.AllyTeam.Skills_Deck.InsertRandom(CustomMethods.MagicBook_Skill.Random(this.BChar.GetRandomClass().Main));
            BasicMethods.BV_ExceptDeck.AddSkill(Skill.TempSkill("S_Koakuma_P", this.BChar, this.BChar.MyTeam));
            //CustomMethods.MagicBook_Skill_Init(this.BChar);
            //BattleSystem.instance.AllyTeam.Add(CustomMethods.MagicBook_Skill.Random(this.BChar.GetRandomClass().Main), true);
            //BattleSystem.DelayInput(this.Del(this.BChar));
        }
        //public IEnumerator Del(BattleChar MainChar)
        //{
        //    CustomMethods.MagicBook_Skill_Init(this.BChar);
        //    List<Skill> BookList = new List<Skill>();
        //    var RandomList = CustomMethods.MagicBook_Skill.OrderBy(x => MainChar.GetRandomClass().Main.RandomInt(CustomMethods.MagicBook_Skill.Count)).Take(3);
        //    BookList.AddRange(RandomList);
        //    yield return BattleSystem.I_OtherSkillSelect(BookList, ChoosedBook, CustomMethods.KoakumaLanguage("Battle/Description/Koakuma_MagicBook_AddDeck"));
        //    BasicMethods.BV_ExceptDeck.AddSkill(Skill.TempSkill("S_Koakuma_P", this.BChar, this.BChar.MyTeam));
        //    void ChoosedBook(SkillButton skillButton)
        //    {
        //        BattleSystem.instance.AllyTeam.Skills_Deck.InsertRandom(this.BChar.GetRandomClass().Main, skillButton.Myskill);
        //        //CustomMethods.MagicBook_Name_Add(skillButton.Myskill.MySkill.KeyID);
        //    }
        //}
    }
}