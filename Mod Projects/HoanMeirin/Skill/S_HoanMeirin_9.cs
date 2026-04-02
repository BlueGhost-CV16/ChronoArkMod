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
	/// 华符「幻影阵」
	/// 常态只施加[飞花落叶]。
	/// 蓄势：额外施加[张灯结彩]。
	/// </summary>
    public class S_HoanMeirin_9: Skill_Extended_HoanMeirin
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            MySkill.MySkill.Effect_Target.Buffs.Clear();
            this.TargetBuff.Clear();
            Targets[0].BuffAdd("B_HoanMeirin_9_S", this.BChar);
            if (HoanMeirin_Charged)
            {
                Targets[0].BuffAdd("B_HoanMeirin_9_T", this.BChar);
                this.BChar.MyTeam.CharacterDraw(Targets[0]);
            }
        }
    }
}