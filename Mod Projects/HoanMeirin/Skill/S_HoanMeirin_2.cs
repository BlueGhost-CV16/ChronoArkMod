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
	/// 红寸劲
	/// 如果暴击，进行一次70%攻击力的追加攻击。
	/// 蓄势：获得致命与暴击率+25%。
	/// </summary>
    public class S_HoanMeirin_2: Skill_Extended_HoanMeirin, IP_SkillUse_Target
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
        }
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (SP.SkillData == this.MySkill && Cri)
            {
                BattleSystem.DelayInputAfter(this.PlusHit(hit, DMG));
            }
        }
        public IEnumerator PlusHit(BattleChar TempChar, int DMG)
        {
            Skill skill = Skill.TempSkill("S_HoanMeirin_2_0", this.BChar, this.BChar.MyTeam);
            skill.PlusHit = true;
            skill.FreeUse = true;
            skill.MySkill.Effect_Target.DMG_Base = DMG / 2;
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
            this.PlusSkillStat.cri = 10f;
            this.Fatal = true;
            this.IgnoreTaunt = true;
        }
    }
}