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
namespace HoanMeirin
{
	/// <summary>
	/// 虎劲
	/// 优先抽取一个目标的攻击技能。
	/// </summary>
    public class S_HoanMeirin_0 : Skill_Extended_HoanMeirin
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (base.HoanMeirin_Charged)
            {
                Targets[0].MyTeam.CharacterDraw(Targets[0]);
                BattleSystem.DelayInputAfter(this.BuffAdd(Targets[0]));
            }
        }
        private IEnumerator BuffAdd(BattleChar Target)
        {
            Target.BuffAdd("B_HoanMeirin_0_S", this.BChar);
            Target.BuffAdd("B_HoanMeirin_0_T", this.BChar);
            yield return null;
        }
    }
}