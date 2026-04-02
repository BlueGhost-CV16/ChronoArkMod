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
    /// 魔女契约
    /// 获得可以解除的干扰减益时，如果使魔不处于无法行动状态，解除自身的干扰减益，并将其施加给使魔。
    /// </summary>
    public class B_Koakuma_R_P_0_1 : Buff, IP_DamageTake, IP_BuffAddAfter, IP_SkillUseHand_Team
    {
        Buff MainBuff = null;
        public bool MainBuff_Check()
        {
            MainBuff = null;
            if (BattleSystem.instance != null)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                {
                    if (battleChar.BuffFind("B_Koakuma_R_P_0_0"))
                    {
                        MainBuff = battleChar.BuffReturn("B_Koakuma_R_P_0_0");
                    }
                }
            }
            //else if (MainBuff.BChar.IsDead)
            //{
            //    MainBuff = null;
            //}
            return MainBuff != null;
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusStat.DMGTaken = -20;
            if (BattleSystem.instance != null)
            {
                MainBuff_Check();
            }
        }
        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (Dmg > 0 && Target == this.BChar && MainBuff_Check())
            {
                MainBuff.BChar.MagicPower_Change(1);
            }
        }
        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (BuffTaker == this.BChar && addedbuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl && !addedbuff.IsHide && !addedbuff.CantDisable &&
              MainBuff_Check() && (!MainBuff?.BChar.GetStat.Stun ?? true))
            {
                addedbuff.SelfDestroy();
                MainBuff.BChar.BuffAdd(addedbuff.BuffData.Key, this.BChar);
            }
        }
        public void SKillUseHand_Team(Skill skill)
        {
            if (skill.AP == 0 && skill.Master == this.BChar && MainBuff_Check() && MainBuff.BChar.MagicPower_Change(-2))
            {
                BattleSystem.instance.AllyTeam.AP++;
            }
        }
    }
}