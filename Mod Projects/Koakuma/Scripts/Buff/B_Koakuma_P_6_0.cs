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
    /// 黑珍珠的加护
    /// 重复释放自身下一个出手的技能。
    /// 触发后解除。
    /// </summary>
    public class B_Koakuma_P_6_0 : Buff, IP_SkillUseHand_Team
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void SKillUseHand_Team(Skill skill)
        {
            if (skill.Master == this.BChar)
            {
                BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(
                  skill.Master, skill.CloneSkill(true, skill.Master), false, false, false));
                this.SelfDestroy();
            }
        }
    }
}