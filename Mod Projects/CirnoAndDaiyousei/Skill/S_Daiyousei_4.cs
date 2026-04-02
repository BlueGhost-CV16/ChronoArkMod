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
	/// 无名「无名之花的绽放」
	/// 给予所有拥有不少于2层的“大酱的照料”的友军受到治疗量增加20%的增益（持续2回合）。
	/// </summary>
    public class S_Daiyousei_4:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar BattleChar in Targets)
            {
                if (BattleChar.HP < BattleChar.Recovery)
                {
                    BattleSystem.DelayInput(BuffAdd(BattleChar));
                }
            }
        }
        private IEnumerator BuffAdd(BattleChar BattleChar)
        {
            BattleChar.BuffAdd("B_Daiyousei_0", this.BChar);
            yield break;
        }
    }
}