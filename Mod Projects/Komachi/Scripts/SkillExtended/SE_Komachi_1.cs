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
namespace Komachi
{
	/// <summary>
	/// 距离0~5：抽取1个技能；距离6~10：恢复1点法力值。
	/// </summary>
    public class SE_Komachi_1 : Skill_Extended_Komachi
    {
        public override void Init()
        {
            base.Init();
            base.Distance_Left = 0;
            base.Distance_Right = 10;
            base.Distance_Named = false;
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (MainP.Distance_Check(0, 5))
            {
                BattleSystem.instance.AllyTeam.Draw();
            }
            if (MainP.Distance_Check(6, 10))
            {
                BattleSystem.instance.AllyTeam.AP++;
            }
        }
    }
}