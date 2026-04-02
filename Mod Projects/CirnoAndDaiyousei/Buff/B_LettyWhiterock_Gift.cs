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
    /// 蕾蒂遗物buff
    /// </summary>
    public class B_LettyWhiterock_Gift : Buff, IP_Hit, IP_DamageTakeChange
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (!SP.UseStatus.Info.Ally)
            {
                SP.UseStatus.BuffAdd("B_LettyWhiterock_T_0", this.BChar, PlusTagPer : 100, RemainTime: 3);
            }
        }
        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (Hit.Info.Ally && User.BuffFind("B_LettyWhiterock_T_0"))
            {
                return (int)(Dmg * (1 - 0.099 * User.BuffReturn("B_LettyWhiterock_T_0").StackNum));
            }
            else
            {
                return Dmg;
            }
        }
    }
}