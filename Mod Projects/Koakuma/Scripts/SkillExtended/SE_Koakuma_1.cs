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
	/// 「谜之魔法书」
	/// 生成1本随机的魔法书。
	/// 解读：放逐该技能，随机展示3本魔法书，选择其中1本生成。
	/// </summary>
    public class SE_Koakuma_1 : Skill_Extended_Koakuma
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            CustomMethods.Read_Again();
        }
        //public override void KoakumaReaded()
        //{
        //    base.KoakumaReaded();
        //    this.Koakuma_Readed = false;
        //    BattleSystem.DelayInput(this.Del(this.BChar));
        //}
        //public IEnumerator Del(BattleChar MainChar)
        //{
        //    CustomMethods.MagicBook_Skill_Init(this.BChar);
        //    List<Skill> BookList = new List<Skill>();
        //    var RandomList = CustomMethods.MagicBook_Skill.OrderBy(x => MainChar.GetRandomClass().Main.RandomInt(CustomMethods.MagicBook_Skill.Count)).Take(3);
        //    BookList.AddRange(RandomList);
        //    yield return BattleSystem.I_OtherSkillSelect(BookList, ChoosedBook, CustomMethods.KoakumaLanguage("Battle/Description/Koakuma_MagicBook_Add"));
        //    void ChoosedBook(SkillButton skillButton)
        //    {
        //        BattleSystem.instance.AllyTeam.Add(skillButton.Myskill, true);
        //        CustomMethods.MagicBook_Name_Add(skillButton.Myskill.MySkill.KeyID);
        //    }
        //}
    }
}