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
	/// 寒符「Cold Snap」
	/// 如果指向的目标拥有不小于4层的[寒气]减益，向所有敌人施加1层[寒气]减益。
	/// </summary>
    public class S_LettyWhiterock_3 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar BattleChar in Targets)
            {
                if (BattleChar.BuffReturn("B_LettyWhiterock_T_0")?.StackNum >= 6)
                {
                    foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                    {
                        battleChar.BuffAdd("B_LettyWhiterock_T_0", this.BChar);
                    }
                }
            }
        }
    }
}