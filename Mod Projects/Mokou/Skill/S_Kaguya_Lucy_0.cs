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
	/// 露西的学习-神宝「耀眼的龙玉」
	/// 你是一个值得尊敬的对手，但是，我们也有不能不完成的使命！——露西
	/// </summary>
    public class S_Kaguya_Lucy_0:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar BattleChar in Targets)
            {
                BattleChar.Heal(BChar, (int)((float)BattleChar.GetStat.maxhp * 0.3f), Cri: false, Force: true);
            }
        }
    }
}