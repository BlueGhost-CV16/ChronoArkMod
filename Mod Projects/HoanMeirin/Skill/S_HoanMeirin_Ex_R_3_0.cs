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
    /// 命中时以造成的伤害值追加一次攻击。
    /// </summary>
    public class S_HoanMeirin_Ex_R_3_0 : Skill_Extended_HoanMeirin, IP_SkillUse_Target
    {
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (SP.SkillData == this.MySkill)
            {
                BattleSystem.DelayInputAfter(this.PlusHit(hit, DMG));
            }
        }
        public IEnumerator PlusHit(BattleChar TempChar, int DMG)
        {
            Skill skill = Skill.TempSkill("S_HoanMeirin_Ex_R_3_0_0", this.BChar, this.BChar.MyTeam);
            skill.PlusHit = true;
            skill.FreeUse = true;
            skill.MySkill.Effect_Target.DMG_Base = DMG;
            if (this.MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_ally)
            {
                skill.MySkill.Target = this.MySkill.MySkill.Target;
            }
            if (TempChar != null || TempChar.IsDead)
            {
                yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ForceAction(skill, TempChar, false, false, false, null));
            }
            else if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
            {
                yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ForceAction(skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(this.BChar.GetRandomClass().Main), false, false, false, null));
            }
            yield break;
        }
        public override void HoanMeirinCharged()
        {
            base.HoanMeirinCharged();
            //base.HoanMeirin_Charged = false;
            //this.SkillParticleOff();
            SkillChange("S_HoanMeirin_Ex_R_3_1");
        }
    }
}