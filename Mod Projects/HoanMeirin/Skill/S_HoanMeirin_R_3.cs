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
	/// 红炮
	/// </summary>
    public class S_HoanMeirin_R_3: Skill_Extended_HoanMeirin
    {
        public override void HoanMeirinCharged()
        {
            base.HoanMeirinCharged();
            base.HoanMeirin_Charged = false;
            this.SkillParticleOff();
            SkillChange("S_HoanMeirin_Ex_R_3_0");
        }
    }
}