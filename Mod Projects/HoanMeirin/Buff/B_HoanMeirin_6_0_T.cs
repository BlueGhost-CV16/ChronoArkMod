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
    /// Counter Hit！
    /// </summary>
    public class B_HoanMeirin_6_0_T : Buff, IP_SkillUse_User_After
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.hit = -30f;
        }
        public void SkillUseAfter(Skill SkillD)
        {
            base.SelfDestroy(false);
        }
    }
}