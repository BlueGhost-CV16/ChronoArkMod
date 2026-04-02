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
	/// 根据消耗的费用的2倍的值，本回合内额外视为处于该距离。
	/// </summary>
    public class SE_Komachi_0 : Skill_Extended_Komachi
    {
        public override void Init()
        {
            base.Init();
            base.Distance_Named = false;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            MainP.Distance_TurnEx.Add(this.MySkill.UsedApNum * 2);
        }
    }
}