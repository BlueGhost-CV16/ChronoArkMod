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
namespace Youmu
{
    /// <summary>
    /// 樱符「西行樱吹雪」
    /// 这个技能将造成痛苦伤害而非物理伤害。
    /// </summary>
    public class S_Yuyuko_5 : Skill_Extended, IP_ChangeDamageState
    {
        public void ChangeDamageState(SkillParticle SP, BattleChar Target, int DMG, bool Cri, ref bool ToHeal, ref bool ToPain)
        {
            if (SP.SkillData.MySkill.KeyID == this.MySkill.MySkill.KeyID)
            {
                ToPain = true;
            }
        }
    }
}