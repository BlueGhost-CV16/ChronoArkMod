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
namespace Youmu
{
    /// <summary>
    /// 引导攻击
    /// 受到的下一次伤害增加20%。
    /// 受到伤害时解除。
    /// </summary>
    public class B_Youmu_Soul : Buff, IP_DamageTakeChange_sumoperation
    {
        public override string DescExtended()
        {
            if (BattleSystem.instance != null)
            {
                return base.DescExtended().Replace("&a", this.StackNum.ToString());
            }
            return null;
        }
        public override void BuffStat()
        {
            base.BuffStat();
        }
        public void DamageTakeChange_sumoperation(BattleChar Hit, BattleChar User, int Dmg, bool Cri, ref int PlusDmg, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (User.Info.KeyData == "Youmu")
            {
                PlusDmg += this.StackNum;
            }
        }
    }
}