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
    /// 紫宝石的加护
    /// 闪避下一次攻击。
    /// </summary>
    public class B_Koakuma_P_3_0 : Buff, IP_Dodge
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusStat.PerfectDodge = true;
        }
        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            if (Char == this.BChar)
            {
                this.SelfDestroy();
            }
        }
    }
}