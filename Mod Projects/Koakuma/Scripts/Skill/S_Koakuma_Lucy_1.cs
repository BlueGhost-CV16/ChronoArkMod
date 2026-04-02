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
	/// 书符「无名的魔法书」
	/// 抽取2个技能，进行1次魔法书收集，随后进行1次阅读。
	/// 解读：使用时，额外抽取1个技能。
	/// </summary>
    public class S_Koakuma_Lucy_1 : Skill_Extended_MagicBook
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.instance.AllyTeam.Draw(2);
            if (base.Koakuma_Readed)
            {
                BattleSystem.instance.AllyTeam.Draw();
            }
            BattleChar Koakuma = BattleSystem.instance.AllyTeam.AliveChars.Find((BattleChar a) => a.Info.KeyData == "Koakuma");
            if (Koakuma != null)
            {
                BattleSystem.DelayInput(CustomMethods.MagicBook_Collect(Koakuma));
                CustomMethods.Read_Again();
            }
        }
    }
}