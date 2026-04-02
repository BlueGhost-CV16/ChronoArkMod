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
    /// 樱符「Sense of Cherry Blossom」
    /// </summary>
    public class S_Yuyuko_2 : Skill_Extended
    {
        //public void SkillCasting(CastingSkill ThisSkill)
        //{
        //    this.BChar.BuffAdd("B_Yuyuko_S_2", this.BChar, false, 0, false, -1, false);
        //}
        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            if (BattleSystem.instance != null && this.BChar.BuffFind("B_Yuyuko_S_2", false))
            {
                this.BChar.BuffRemove("B_Yuyuko_S_2", false);
            }
        }
    }
}