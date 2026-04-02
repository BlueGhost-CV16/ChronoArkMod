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
	/// 希望
	/// </summary>
    public class B_Daiyousei_Hope_R_3_0 : Buff, IP_SkillUse_Target, IP_SkillMiss_User
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (DMG > 0 && SP.UseStatus.Info.Ally != hit.Info.Ally && SP.UseStatus == this.BChar && SP.ALLTARGET.Count == 1 && !SP.SkillData.FreeUse)
            {
                BattleSystem.DelayInput(PlusHit(hit));
            }
        }
        public void MissEffect(BattleChar hit, SkillParticle SP)
        {
            if (SP.UseStatus.Info.Ally != hit.Info.Ally && SP.UseStatus == this.BChar && SP.ALLTARGET.Count == 1 && !SP.SkillData.FreeUse)
            {
                BattleSystem.DelayInput(PlusHit(hit));
            }
        }
        private IEnumerator PlusHit(BattleChar Attacker)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            Skill skill2 = Skill.TempSkill("S_Daiyousei_Hope_P_0", this.Usestate_F, this.Usestate_F.MyTeam);
            skill2.PlusHit = true;
            skill2.FreeUse = true;
            BChar.ParticleOut(skill2, Attacker);
            yield break;
        }
    }
}