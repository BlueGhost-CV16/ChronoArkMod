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
namespace Koakuma
{
    /// <summary>
    /// 标记
    /// </summary>
    public class B_Koakuma_Boss_8 : Buff, IP_WaitButton, IP_SkillUseHand_Team
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void SKillUseHand_Team(Skill skill)
        {
            this.SelfDestroy();
        }
        public void UseWaitButton()
        {
            this.SelfDestroy();
        }
    }
}