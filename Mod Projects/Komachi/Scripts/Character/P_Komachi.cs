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
    /// 小野塚小町
    /// Passive:
    /// 操纵距离程度的能力——根据手中的技能数赋予自身“距离”。
    /// 自身的技能在特定的“距离”使用时，会产生更加强大的效果。
    /// 滥用职权的死神——使用技能命中敌人时，如果是本回合第一次命中，向其施加1种随机怨灵减益。
    /// </summary>
    public class P_Komachi : Passive_Char, IP_BattleStart_Ones, IP_SkillUse_Target//, IP_PlayerTurn
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void BattleStart(BattleSystem Ins)
        {
            if (BattleSystem.instance.GetBattleValue<BV_Komachi_Distance>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Komachi_Distance());
                if (!BattleSystem.instance.AllyTeam.LucyChar.BuffFind("B_Komachi_P"))
                {
                    UnityEngine.Debug.Log("添加露西buff");
                    BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_Komachi_P", BattleSystem.instance.AllyTeam.LucyChar);
                }
            }
            //this.BChar.BuffAdd("B_Komachi_P", this.BChar);
        }
        //public void Turn()
        //{
        //    if (BattleSystem.instance.GetBattleValue<BV_Komachi_Distance>() == null)
        //    {
        //        //Debug.Log("新建BV");
        //        BattleSystem.instance.BattleValues.Add(new BV_Komachi_Distance());
        //    }
        //    if (!BattleSystem.instance.AllyTeam.LucyChar.BuffFind("B_Komachi_P"))
        //    {
        //        UnityEngine.Debug.Log("添加露西buff");
        //        BattleSystem.DelayInputAfter(this.Buffadd());
        //        //BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_Komachi_P", BattleSystem.instance.AllyTeam.LucyChar);
        //    }
        //}
        IEnumerator Buffadd(BattleChar battleChar)
        {
            battleChar.BuffAdd_Komachi(this.BChar);
            yield return null;
        }
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (SP.SkillData.Master == this.BChar && !hit.Info.Ally && !hit.BuffFind("B_Komachi_P_0", false) && SP.SkillData.IsDamage)
            {
                hit.BuffAdd("B_Komachi_P_0", this.BChar);
                BattleSystem.DelayInputAfter(this.Buffadd(hit));
                //hit.BuffAdd_Komachi(this.BChar);
            }
        }
    }
}