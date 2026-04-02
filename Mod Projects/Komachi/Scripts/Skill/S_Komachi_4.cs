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
	/// 无间之道
	/// 距离3-5：指向所有敌人。
	/// </summary>
    public class S_Komachi_4 : Skill_Extended_Komachi
    {
        public override void Init()
        {
            base.Init();
            base.Distance_Left = 3;
            base.Distance_Right = 5;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (Distance_Changed)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
                {
                    if (battleChar != Targets[0])
                    {
                        Targets.Add(battleChar);
                    }
                }
            }
        }
    }
}