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
    /// 偷懒
    /// 使用手中持有者为自己的技能时，失去1点法力值。
    /// 受到伤害后解除。
    /// </summary>
    public class B_HoanMeirin_Komachi : Buff, IP_DamageTakeFinalOnlyHP//, IP_DamageTake
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.AggroPer = 100;
        }
        //public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        //{
        //    base.SelfDestroy(false);
        //}
        public void DamakeTakeFinal(BattleChar User, int Dmg, bool Cri, bool Pain, ref bool resist)
        {
            base.SelfDestroy(false);
        }
        public override void DestroyByTurn()
        {
            base.DestroyByTurn();
            if (this.BChar.HP < this.BChar.Recovery)
            {
                int num = this.BChar.Recovery - this.BChar.HP;
                this.BChar.Heal(this.BChar, (float)num, false, false, null);
            }
        }
        //public override void SelfdestroyPlus()
        //{
        //    base.SelfdestroyPlus();
        //    if (this.BChar.HP < this.BChar.Recovery)
        //    {
        //        int num = this.BChar.Recovery - this.BChar.HP;
        //        this.BChar.Heal(this.BChar, (float)num, false, false, null);
        //    }
        //}
    }
}