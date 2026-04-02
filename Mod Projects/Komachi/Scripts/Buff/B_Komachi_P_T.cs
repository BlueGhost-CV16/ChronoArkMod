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
namespace Komachi
{
    /// <summary>
    /// 怨灵Buff基类
    /// </summary>
    public class B_Komachi_P_T : Buff, IP_Hit
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (Dmg > 0 && SP.SkillData.Master.Info.Ally)
            {
                this.SelfStackDestroy();
            }
        }
    }
}