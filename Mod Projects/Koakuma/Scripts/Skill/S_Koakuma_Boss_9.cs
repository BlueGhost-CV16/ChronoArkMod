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
using System.Runtime.InteropServices;
namespace Koakuma
{
    /// <summary>
    /// 魔符「逼近的威胁」
    /// 对敌人进行治疗时，超过体力极限的部分将会以等额的数值治疗自身。
    /// </summary>
    public class S_Koakuma_Boss_9 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            foreach (BattleChar b in Targets)
            {
                b.BuffAdd("B_Koakuma_Boss_9", this.BChar);
            }
            base.SkillUseSingle(SkillD, Targets);
        }
    }
}