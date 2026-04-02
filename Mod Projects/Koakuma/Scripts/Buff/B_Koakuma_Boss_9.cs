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
    public class B_Koakuma_Boss_9 : Buff, IP_Healed
    {
        public override void BuffOneAwake()
        {
            BattleSystem.DelayInput(this.Effect());
            base.BuffOneAwake();
        }
        public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
        {
            if (OverHeal >= 1 && HealedChar.Info.Ally && this.Usestate_L != this.BChar)
            {
                this.Usestate_L.Heal(this.Usestate_L, OverHeal, false);
            }
        }
        public IEnumerator Effect()
        {
            this.SelfDestroy();
            yield break;
        }
    }
}