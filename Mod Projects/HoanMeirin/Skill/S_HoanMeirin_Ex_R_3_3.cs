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
	/// 该技能的基础伤害值基于炽击「大鹏坠击拳」-铁山靠。
	/// 倒计时期间不可行动并受到伤害变为0。
	/// </summary>
    public class S_HoanMeirin_Ex_R_3_3 : Skill_Extended_HoanMeirin, IP_DamageChange, IP_SkillCastingQuit
    {
        public void SkillCastingQuit(CastingSkill ThisSkill)
        {
            BattleSystem.DelayInputAfter(Del(ThisSkill));
        }
        private IEnumerator Del(CastingSkill ThisSkill)
        {
            yield return new WaitForFixedUpdate();
            if (BattleSystem.instance.CastSkills.Any((CastingSkill i) => i != ThisSkill && i.skill.MySkill.KeyID == "S_HoanMeirin_Ex_R_3_3") ||
              BattleSystem.instance.SaveSkill.Any((CastingSkill i) => i != ThisSkill && i.skill.MySkill.KeyID == "S_HoanMeirin_Ex_R_3_3"))
            {
                yield break;
            }
            foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                aliveChar.BuffRemove("B_HoanMeirin_R_3_S");
                aliveChar.BuffRemove("B_HoanMeirin_R_3_0_S");
            }
        }
        //public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        //{
        //    base.SkillUseSingle(SkillD, Targets);
        //    this.BChar.BuffRemove("B_HoanMeirin_R_3_S");
        //    this.BChar.BuffRemove("B_HoanMeirin_R_3_0_S");
        //}
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (View)
            {
                return Damage;
            }
            if (Target is BattleEnemy && Target.Info.EnemyCate != GDEItemKeys.EnemyCategory_ECategory_TrialEnemy && 20f >= Misc.NumToPer((float)Target.GetStat.maxhp, (float)Target.HP))
            {
                Target.HPToZero();
                //if (this.BChar.Info.KeyData == GDEItemKeys.Character_Ilya)
                //{
                //    BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(this.BChar.GetTopPos(), this.BChar.Info.GetData.Text_Character[0], false));
                //}
                return 0;
            }
            return Damage;
        }
        //public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        //{
        //    BattleSystem.DelayInput(this.PlusHit(hit, DMG));
        //}
        //public IEnumerator PlusHit(BattleChar Target, int DMG)
        //{
        //    Skill skill = Skill.TempSkill("S_HoanMeirin_Ex_R_3_3", this.BChar, this.BChar.MyTeam);
        //    //skill.Counting = 1;
        //    skill.PlusHit = true;
        //    skill.FreeUse = true;
        //    skill.MySkill.Effect_Target.DMG_Base = DMG;
        //    BattleSystem.DelayInputAfter(BattleSystem.instance.ForceAction(skill, Target, false, false, false));
        //    yield return null;
        //}
    }
}