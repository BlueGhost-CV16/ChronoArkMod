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
    /// 冬符「Flower Wither Away」
    /// 如果指向的目标中，有目标的[寒气]层数不小于5，该技能将造成痛苦伤害。
    /// </summary>
    public class S_LettyWhiterock_2 : Skill_Extended, IP_ChangeDamageState
    {
        public void ChangeDamageState(SkillParticle SP, BattleChar Target, int DMG, bool Cri, ref bool ToHeal, ref bool ToPain)
        {
            if (Target.BuffReturn("B_LettyWhiterock_T_0")?.StackNum >= 6)
            {
                ToPain = true;
            }
        }
    }
}