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
	/// 「Perfect Freeze」
	/// 本场战斗内，该角色施加的冻结会追加使受到的痛苦伤害变为1的效果。
	/// </summary>
    public class B_Cirno_S_R_2:Buff, IP_BuffAdd, IP_BuffRemove, IP_Hit, IP_Dodge
    {
        public override string DescExtended()
        {
            return base.DescExtended()?.Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, 50f)).ToString());
        }
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            if (BuffTaker == this.BChar && addedbuff.BuffData.Key == "B_Cirno_T_1")
            {
                this.PlusStat.AggroPer = 80;
                Frozen = true;
            }
        }
        public void BuffRemove(BattleChar buffMaster, Buff buff)
        {
            if (buffMaster == this.BChar && buff.BuffData.Key == "B_Cirno_T_1")
            {
                this.PlusStat.AggroPer = 0;
                Frozen = false;
            }
        }
        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (Frozen && Dmg >= 1 && !SP.UseStatus.Info.Ally)
            {
                Skill skill = Skill.TempSkill("S_Cirno_R_1_0", this.BChar, this.BChar.MyTeam);
                skill.PlusHit = true;
                BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, SP.UseStatus, false, false, true, null));
            }
        }
        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            if (Frozen && Char == this.BChar && !SP.UseStatus.Info.Ally)
            {
                Skill skill = Skill.TempSkill("S_Cirno_R_1_0", this.BChar, this.BChar.MyTeam);
                skill.PlusHit = true;
                BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, SP.UseStatus, false, false, true, null));
            }
        }
        private bool Frozen = true;
    }
}