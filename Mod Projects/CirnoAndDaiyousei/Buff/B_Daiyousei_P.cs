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
    /// 大酱的援护
    /// </summary>
    public class B_Daiyousei_P : Buff, IP_Hit, IP_Dodge, IP_DamageTake
    {
        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
        {
            if (this.BChar.Info.Ally && !this.Usestate_F.IsDead && Dmg > 0 && BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>()?.B_Daiyousei_S_R_2 == true)
            {
                BattleSystem.DelayInput(this.DaiyouseiHeal());
                //this.BChar.Heal(Usestate_F, Usestate_F.Info.get_stat.reg * 0.1f, Usestate_F.GetCri());
            }
        }
        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            if (!this.Usestate_F.IsDead && Char == this.BChar && SP.SkillData.IsDamage)
            {
                //BattleSystem.DelayInput(this.DaiyouseiHeal());
                float num = Usestate_F.Info.get_stat.reg * 0.1f;
                this.BChar.Heal(Usestate_F, num < 1 ? 1 : num, Usestate_F.GetCri());
            }
        }
        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (!this.Usestate_F.IsDead && SP.SkillData.IsDamage)
            {
                //BattleSystem.DelayInput(this.DaiyouseiHeal());
                float num = Usestate_F.Info.get_stat.reg * 0.1f;
                this.BChar.Heal(Usestate_F, num < 1 ? 1 : num, Usestate_F.GetCri());
            }
        }
        public IEnumerator DaiyouseiHeal()
        {
            yield return new WaitForSecondsRealtime(0.1f);
            float num = Usestate_F.Info.get_stat.reg * 0.1f;
            this.BChar.Heal(Usestate_F, num < 1 ? 1 : num, Usestate_F.GetCri());
            yield break;
        }
    }
}