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
	/// 脱魂的仪式
	/// 抽取1个技能。
	/// 本场战斗中，在计算距离时，被选择的技能及其同名的技能，可以计入也可以不计入距离。
	/// </summary>
    public class S_Komachi_R_2 : Skill_Extended_Komachi
    {
        public override void Init()
        {
            base.Init();
            base.Distance_Named = false;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.instance.AllyTeam.Draw();
        }
        public override void SkillTargetSingle(List<Skill> Targets)
        {
            base.SkillTargetSingle(Targets);
            if (!MainP.Distance_ExceptSkill_Keyid.Contains(Targets[0].MySkill.KeyID))
            {
                MainP.Distance_ExceptSkill_Keyid.Add(Targets[0].MySkill.KeyID);
                MainP.Distance_ExceptSkill_Name.Add(Targets[0].MySkill.Name);
            }
        }
    }
}