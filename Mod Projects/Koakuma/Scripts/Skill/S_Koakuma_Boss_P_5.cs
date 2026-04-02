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
    /// 「芙蓉石的长年隔绝」
    /// 如果命中的目标拥有“芙蓉石的长年隔绝”增益，以倒计时1的形式追加释放「芙蓉石的终焉轮回」。
    /// </summary>
    public class S_Koakuma_Boss_P_5 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (Targets[0].BuffFind("B_Koakuma_Boss_P_5"))
            {
                List<BattleChar> list = new List<BattleChar>();
                Skill skill = Skill.TempSkill("S_Koakuma_Boss_P_5_0", this.BChar, this.BChar.MyTeam);
                list.AddRange((this.BChar as BattleEnemy).Ai.TargetSelect(skill));
                BattleSystem.instance.EnemyCastEnqueue(this.BChar as BattleEnemy, skill, list, BattleSystem.instance.AllyTeam.TurnActionNum + 1, false);
            }
        }
    }
}