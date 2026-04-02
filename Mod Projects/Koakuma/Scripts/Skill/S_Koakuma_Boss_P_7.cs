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
    /// 「萤石的时空残影」
    /// 消耗2点法力值，如果队伍的法力值不足2点，以倒计时2的形式追加释放「萤石的怠惰现象」。
    /// </summary>
    public class S_Koakuma_Boss_P_7 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (BattleSystem.instance.AllyTeam.AP < 2)
            {
                //BattleSystem.instance.AllyTeam.AP = 0;
                List<BattleChar> list = new List<BattleChar>();
                Skill skill = Skill.TempSkill("S_Koakuma_Boss_P_7_0", this.BChar, this.BChar.MyTeam);
                list.AddRange((this.BChar as BattleEnemy).Ai.TargetSelect(skill));
                BattleSystem.instance.EnemyCastEnqueue(this.BChar as BattleEnemy, skill, list, BattleSystem.instance.AllyTeam.TurnActionNum + 2, false);
            }
            //else
            //{
            //}
            BattleSystem.instance.AllyTeam.AP--;
        }
    }
}