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
namespace CirnoAndDaiyousei
{
    /// <summary>
    /// 寒气结晶
    /// 回合开始时，给予所有敌人1层[寒气]。
    /// 受到攻击后，给予攻击者1层[寒气]。
    /// 受到带有寒气的敌人攻击时，敌人每拥有1层[寒气]，受到的伤害降低9.9%。
    /// </summary>
    public class LettyWhiterockGift : PassiveItemBase, IP_PlayerTurn//, IP_DamageTakeChange_sumoperation//, IP_DamageTakeChange
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void Turn()
        {
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (!battleChar.BuffFind("B_LettyWhiterock_Gift"))
                {
                    battleChar.BuffAdd("B_LettyWhiterock_Gift", BattleSystem.instance.DummyChar);
                }
            }
            foreach (BattleChar battleChar in BattleSystem.instance.EnemyList)
            {
                battleChar.BuffAdd("B_LettyWhiterock_T_0", BattleSystem.instance.DummyChar, PlusTagPer: 100, RemainTime: 3);
            }
            base.ShinyEffect();
        }
        //public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        //{
        //    if (Hit.Info.Ally && User.BuffFind("B_LettyWhiterock_T_0"))
        //    {
        //        return (int)(Dmg * (1 - 0.099 * User.BuffReturn("B_LettyWhiterock_T_0").StackNum));
        //    }
        //    else
        //    {
        //        return Dmg;
        //    }
        //}
        //public void DamageTakeChange_sumoperation(BattleChar Hit, BattleChar User, int Dmg, bool Cri, ref int PlusDmg, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        //{
        //    if (Hit.Info.Ally && User.BuffFind("B_LettyWhiterock_T_0"))
        //    {
        //        PlusDmg = (int)(-1 * Dmg * 0.099 * User.BuffReturn("B_LettyWhiterock_T_0").StackNum);
        //    }
        //    else
        //    {
        //        PlusDmg = 0;
        //    }
        //}
    }
}