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
namespace Koakuma
{
    /// <summary>
    /// 翡翠的排挤原理
    /// 保护体力极限。
    /// </summary>
    public class B_Koakuma_P_0_1 : Buff, IP_SkillUseHand_Team
    {

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusStat.Strength = true;
            this.PlusStat.HEALTaken = 50f;
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", ((int)(this.BChar.GetStat.maxhp * 0.04)).ToString());
        }
        public void SKillUseHand_Team(Skill skill)
        {
            if (!skill.BasicSkill && skill.Master == this.BChar)
            {
                BattleSystem.DelayInputAfter(this.Damage());
            }
        }
        public IEnumerator Damage()
        {
            MasterAudio.PlaySound("SE_AcidEffect");
            this.BChar.Damage(this.BChar, (int)(this.BChar.GetStat.maxhp * 0.04), false, true, true);
            yield return new WaitForSecondsRealtime(0.1f);
            yield return new WaitForFixedUpdate();
        }
    }
}