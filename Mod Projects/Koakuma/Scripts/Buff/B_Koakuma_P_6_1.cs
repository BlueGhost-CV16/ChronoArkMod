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
using System.Diagnostics;
namespace Koakuma
{
    /// <summary>
    /// 黑珍珠的求爱信号
    /// 重复释放自身下一个出手的技能。
    /// 触发后解除。
    /// </summary>
    public class B_Koakuma_P_6_1 : Buff, IP_SkillUseHand_Team
    {
        public int Num = 0;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", this.Num.ToString());
        }

        public void SKillUseHand_Team(Skill skill)
        {
            if (skill.Master == this.BChar)
            {
                if (RandomManager.RandomPer(this.BChar.GetRandomClass().Main, 100, Num))
                {
                    this.SelfDestroy();
                }
                else
                {
                    Num += 14;
                    BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(
                      skill.Master, skill.CloneSkill(true, skill.Master), false, false, false));
                    //BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(
                    //  skill.Master, skill.CloneSkill(true, skill.Master), false, false, false));
                }
            }
        }
    }
}