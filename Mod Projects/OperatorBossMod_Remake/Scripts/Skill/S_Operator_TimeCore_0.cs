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
namespace OperatorBossMod_Remake
{
	/// <summary>
	/// 死亡射线
	/// </summary>
    public class S_Operator_TimeCore_0 : Skill_Extended
    {
        public List<BattleChar> TargetAI(BattleEnemy MyBchar)
        {
            return new List<BattleChar>
            {
                BattleSystem.instance.AllyTeam.FindChar_HighHP()
            };
        }
    }
}