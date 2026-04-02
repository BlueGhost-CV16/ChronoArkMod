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
using static UnityEngine.Experimental.UIElements.UxmlAttributeDescription;
namespace HoanMeirin
{
    /// <summary>
    /// 芳波
    /// 如果暴击，额外施加1层[震气]。
    /// </summary>
    public class S_HoanMeirin_5 : Skill_Extended_HoanMeirin, IP_SkillUse_Target
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (base.HoanMeirin_Charged)
            {
                //if (Targets[0] is BattleEnemy && (Targets[0] as BattleEnemy).istaunt)
                //{
                //    Targets[0].BuffScriptReturn("Common_Buff_EnemyTaunt").SelfDestroy(false);
                //}
                //else
                //{
                //    Targets[0].BuffAdd(GDEItemKeys.Buff_B_EnemyTaunt, Targets[0]);
                //}
                //BattleSystem.DelayInputAfter(this.BuffAdd(Targets[0]));
                Skill skill = Skill.TempSkill("S_HoanMeirin_5", this.BChar, this.BChar.MyTeam);
                skill.AutoDelete = 1;
                skill.isExcept = true;
                this.BChar.MyTeam.Add(skill, true);
            }
        }
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (SP.SkillData == this.MySkill && Cri)
            {
                BattleSystem.DelayInputAfter(this.BuffAdd(hit));
            }
        }
        private IEnumerator BuffAdd(BattleChar Target)
        {
            Target.BuffAdd("B_HoanMeirin_5_T", this.BChar);
            yield return null;
        }
        public override void HoanMeirinCharged()
        {
            base.HoanMeirinCharged();
            this.PlusSkillStat.cri = 50f;
        }
    }
}