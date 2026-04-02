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
using BasicMethods;
namespace Koakuma
{
	/// <summary>
	/// </summary>
    public class SE_Koakuma_Boss_1 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.MySkill.AutoDelete = 7;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
            {
                if (skill != this.MySkill)
                {
                    if (skill.AutoDelete == 1)
                    {
                        BattleSystem.DelayInput(skill.I_SkillGoToUsedDeck());
                    }
                    else
                    {
                        skill.AutoDelete--;
                    }
                }
            }
        }
    }
}