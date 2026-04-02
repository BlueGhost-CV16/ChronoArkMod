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
	/// 自然「大酱的精心照料」
	/// 抽取2个技能。
	/// </summary>
    public class S_Daiyousei_Lucy2:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            //MySkill.MySkill.Effect_Target.Buffs.Clear();
            //this.TargetBuff.Clear();
            this.MySkill.Master.MyTeam.Draw(2);
            foreach (BattleChar b in BattleSystem.instance.AllyList)
            {
                if (b.Info.KeyData == "Daiyousei" && !b.IsDead)
                {
                    foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                    {
                        battleChar.BuffAdd("B_Daiyousei_0", b);
                    }
                }
            }
        }
    }
}