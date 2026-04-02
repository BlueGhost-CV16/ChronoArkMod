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
using Spine;
namespace Koakuma
{
    public class SE_Koakuma_Knight_P_Sword_2 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.PlusSkillPerStat.Damage = this.plusPerDamage;
        }
        public int plusPerDamage = 0;
    }
}