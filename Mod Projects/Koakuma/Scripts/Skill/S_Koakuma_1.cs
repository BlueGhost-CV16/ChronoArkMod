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
	/// 书符「魔法书收集」
	/// 进行1次魔法书收集。
	/// 魔力2：抽取1个技能。
	/// 解读：随机生成1个书符技能，附带放逐。
	/// </summary>
    public class S_Koakuma_1 : Skill_Extended_Koakuma
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInput(CustomMethods.MagicBook_Collect(this.BChar));
            if (this.BChar.MagicPower_Change(-2))
            {
                BattleSystem.instance.AllyTeam.Draw();
            }
            if (base.Koakuma_Readed)
            {
                List<Skill> Book_Skill = new List<Skill>();
                foreach (string MagicBook in Book_Name)
                {
                    Skill skill = Skill.TempSkill(MagicBook, this.BChar, this.BChar.MyTeam);
                    //skill.isExcept = true;
                    skill.ExtendedAdd_Battle("SE_Koakuma_Except");
                    Book_Skill.Add(skill);
                }
                BattleSystem.instance.AllyTeam.Add(Book_Skill.Random(this.BChar.GetRandomClass().Main), true);
            }
        }
        //public override void KoakumaReaded()
        //{
        //    base.KoakumaReaded();
        //}
        readonly List<string> Book_Name = new List<string>()
        {
            "S_Koakuma_0", "S_Koakuma_1",
            "S_Koakuma_2", "S_Koakuma_3"
        };
    }
}