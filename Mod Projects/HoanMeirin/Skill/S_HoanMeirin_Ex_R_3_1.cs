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
	/// 炽击「大鹏坠击拳」
	/// 使用时立即给自身施加霸体，倒计时期间自身不可行动。
	/// 释放后以倒计时1的形式释放炽击「大鹏坠击拳」-铁山靠。
	/// </summary>
    public class S_HoanMeirin_Ex_R_3_1: Skill_Extended_HoanMeirin, IP_SkillUse_Target, IP_SkillCastingStart//, IP_SkillCastingQuit
    {
        public void SkillCasting(CastingSkill ThisSkill)
        {
            this.BChar.BuffAdd("B_HoanMeirin_R_2_0_S", this.BChar);
            this.BChar.BuffAdd("B_HoanMeirin_R_3_S", this.BChar);
        }
        //public void SkillCastingQuit(CastingSkill ThisSkill)
        //{
        //    BattleSystem.DelayInputAfter(Del(ThisSkill));
        //}
        //private IEnumerator Del(CastingSkill ThisSkill)
        //{
        //    yield return new WaitForFixedUpdate();
        //    if (BattleSystem.instance.CastSkills.Any((CastingSkill i) => i != ThisSkill && i.skill.MySkill.KeyID == "S_HoanMeirin_Ex_R_3_1") ||
        //      BattleSystem.instance.SaveSkill.Any((CastingSkill i) => i != ThisSkill && i.skill.MySkill.KeyID == "S_HoanMeirin_Ex_R_3_1"))
        //    {
        //        yield break;
        //    }
        //    foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
        //    {
        //        aliveChar.BuffRemove("B_HoanMeirin_R_2_0_S", BChar);
        //    }
        //}
        //public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        //{
        //    base.SkillUseSingle(SkillD, Targets);
        //    this.BChar.BuffRemove("B_HoanMeirin_R_2_0_S");
        //}
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (SP.SkillData == this.MySkill)
            {
                BattleSystem.DelayInputAfter(this.PlusHit(hit, DMG));
            }
        }
        public IEnumerator PlusHit(BattleChar Target, int DMG)
        {
            Skill skill = Skill.TempSkill("S_HoanMeirin_Ex_R_3_2", this.BChar, this.BChar.MyTeam);
            //skill.Counting = 1;
            skill.PlusHit = true;
            skill.FreeUse = true;
            skill.MySkill.Effect_Target.DMG_Base = DMG;
            BattleSystem.DelayInputAfter(BattleSystem.instance.ForceAction(skill, Target, false, false, false));
            yield return null;
        }
    }
}