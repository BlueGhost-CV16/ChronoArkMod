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
    /// 紫水晶的怪异传说
    /// 闪避下1次攻击。\n触发后解除。
    /// </summary>
    public class B_Koakuma_Boss_P_3 : Buff, IP_Dodge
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