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
    /// 红宝石的天作之合
    /// 受到下一次伤害时，恢复相当于伤害量2倍的生命值。
    /// </summary>
    public class B_Koakuma_Boss_P_1 : Buff, IP_DamageTake
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        {
            BattleSystem.DelayInput(this.Del(Dmg));
            base.SelfStackDestroy();
        }
        IEnumerator Del(int Dmg)
        {
            this.BChar.Heal(this.BChar, Dmg * 2, false);
            yield break;
        }
    }
}