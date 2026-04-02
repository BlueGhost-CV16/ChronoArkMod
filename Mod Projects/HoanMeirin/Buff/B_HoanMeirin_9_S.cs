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
    /// 飞花落叶
    /// </summary>
    public class B_HoanMeirin_9_S : Buff, IP_SkillUse_Target, IP_Dodge
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.PlusCriDmg = 20f;
        }
        private int Limit_Time = 0;
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (!this.Usestate_F.IsDead && SP.SkillData.IsDamage && SP.SkillData.MySkill.KeyID != "S_HoanMeirin_P" && Cri && !hit.IsDead && Limit_Time < 20)
            {
                BattleSystem.DelayInput(CustomMethods.Passive_Plushit(hit, this.BChar));
                Limit_Time++;
            }
        }
        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            bool Buff = false;
            foreach (BattleChar battleChar in this.BChar.MyTeam.AliveChars)
            {
                if (battleChar.BuffFind("B_HoanMeirin_9_S"))
                {
                    Buff = true;
                    break;
                }
            }
            if (Char == this.BChar && !Buff && SP.SkillData.IsDamage && !SP.UseStatus.IsDead && Limit_Time < 20)
            {
                BattleSystem.DelayInput(CustomMethods.Passive_Plushit(SP.UseStatus, this.BChar));
                Limit_Time++;
            }
        }
        private int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (Limit_Time != 0)
            {
                Fixed_count++;
            }
            if (Fixed_count >= 20 && !BattleSystem.instance.DelayWait && BattleSystem.instance.ActWindow.On)
            {
                Fixed_count = 0;
                Limit_Time = 0;
            }
        }
    }
}