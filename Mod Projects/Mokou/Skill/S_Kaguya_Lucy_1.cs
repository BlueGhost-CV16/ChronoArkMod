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
namespace Mokou
{
	/// <summary>
	/// 露西的学习-神宝「佛体的金刚石」
	/// 解除所有友军的过载，抽2张牌，恢复2点费用。
	/// 你是一个值得尊敬的对手，但是，我们也有不能不完成的使命！——露西
	/// </summary>
    public class S_Kaguya_Lucy_1:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (BattleSystem.instance.EnemyTeam.AliveChars.Find((BattleChar a) => a.Info.KeyData == "Kaguya").BuffFind("B_Kaguya_Lunatic"))
            {
                MySkill.Master.MyTeam.Draw(1);
                BattleSystem.instance.AllyTeam.AP += 1;
            }
            else
            {
                MySkill.Master.MyTeam.Draw(2);
                BattleSystem.instance.AllyTeam.AP += 2;
                foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
                {
                    aliveChar.Overload = 0;
                }
            }
        }
    }
}