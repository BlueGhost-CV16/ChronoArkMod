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
    /// 恶魔的代偿
    /// 受到治疗后减少1层。
    /// </summary>
    public class B_Koakuma_Boss_7 : Buff, IP_DealDamage, IP_TurnEnd
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", this.Usestate_L.Info.Name);
        }
        public void DealDamage(BattleChar Take, int Damage, bool IsCri, bool IsDot)
        {
            BattleSystem.DelayInput(this.Del(Damage));
        }
        IEnumerator Del(int Damage)
        {
            base.Usestate_L.Heal(this.BChar, (float)(Damage * 0.15), false);
            yield break;
        }
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    if (BattleSystem.instance != null && base.Usestate_L == this.BChar)
        //    {
        //        base.SelfDestroy();
        //    }
        //}
        public void TurnEnd()
        {
            base.SelfDestroy();
        }
    }
}