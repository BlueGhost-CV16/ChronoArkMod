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
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 迷雾「浓雾笼罩的湖面」
	/// 使用时对所有友军施加仅持续1回合的“浓雾笼罩”。
	/// </summary>
    public class S_Daiyousei_1:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            //base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar BattleChar in BattleSystem.instance.AllyList)
            {
                BattleChar.BuffAdd("B_Daiyousei_T_1", this.BChar, RemainTime: 1);
            }
        }
    }
}