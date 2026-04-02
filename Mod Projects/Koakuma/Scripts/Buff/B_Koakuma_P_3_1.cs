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
    /// 闪避所有攻击。
    /// </summary>
    public class B_Koakuma_P_3_1 : Buff, IP_HealChange, IP_DamageTakeChange
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusStat.PerfectDodge = true;
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", this.Usestate_F.Info.Name.ToString());
        }
        public void HealChange(BattleChar Healer, BattleChar HealedChar, ref int HealNum, bool Cri, ref bool Force)
        {
            if (HealedChar == this.BChar && Healer != this.Usestate_F)
            {
                HealNum /= 2;
            }
        }
        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            int result = Dmg;
            if (Hit == this.BChar && User != this.Usestate_F)
            {
                result /= 2;
            }
            return result;
        }
    }
}