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
using Spine;
namespace CirnoAndDaiyousei
{
    /// <summary>
    /// 希望乡
    /// </summary>
    public class B_Daiyousei_Hope_R_3 : Buff, IP_PlayerTurn_1, IP_SkillUse_Team_Target
    {
        public override void Init()
        {
            base.Init();
            //this.OnePassive = true;
            //foreach (BattleChar battleChar in this.BChar.MyTeam.Chars)
            //{
            //    if (battleChar != this.BChar)
            //    {
            //        battleChar.BuffAdd("B_Daiyousei_Hope_R_3_0", this.BChar);
            //    }
            //}
        }
        //public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        //{
        //    if (DMG > 0 && !hit.Info.Ally && SP.UseStatus != this.BChar && SP.ALLTARGET.Count == 1)
        //    {
        //        BattleSystem.DelayInput(PlusHit(hit));
        //    }
        //}
        //public void MissEffect(BattleChar hit, SkillParticle SP)
        //{
        //    if (!hit.Info.Ally && SP.UseStatus != this.BChar && SP.ALLTARGET.Count == 1)
        //    {
        //        BattleSystem.DelayInput(PlusHit(hit));
        //    }
        //}
        private IEnumerator PlusHit(BattleChar Attacker)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            Skill skill2 = Skill.TempSkill("S_Daiyousei_Hope_P_0", this.BChar, this.BChar.MyTeam);
            Skill_Extended skill_Extended = new Skill_Extended();
            if (this.BChar.BuffFind("B_Daiyousei_Hope_0"))
            {
                skill_Extended.PlusSkillPerStat.Damage = (int)(this.BChar.GetStat.atk * 0.1f * this.BChar.BuffReturn("B_Daiyousei_Hope_0")?.StackNum);
            }
            else
            {
                skill_Extended.PlusSkillPerStat.Damage = 0;
            }
            skill2.ExtendedAdd(skill_Extended);
            skill2.PlusHit = true;
            skill2.FreeUse = true;
            BChar.ParticleOut(skill2, Attacker);
            yield break;
        }
        public void Turn1()
        {
            Skill skill = Skill.TempSkill("S_Daiyousei_Hope_0", this.BChar, this.BChar.MyTeam);
            skill.AP = 0;
            skill.isExcept = true;
            BattleSystem.instance.AllyTeam.Add(skill, true);
        }
        public void SkillUseTeam_Target(Skill skill, List<BattleChar> Targets)
        {
            if (!Targets[0].Info.Ally && skill.Master != this.BChar && Targets.Count == 1)
            {
                foreach (BattleChar target in Targets)
                {
                    BattleSystem.DelayInput(this.PlusHit(target));
                }
            }
        }
    }
}