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
using System.Runtime.InteropServices;
namespace Koakuma
{
    /// <summary>
    /// 魔符「怒风号令」
    /// 其他的所有友军追加释放1次倒计时为2的「谜之魔法书」。
    /// </summary>
    public class S_Koakuma_Boss_5 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.instance.AllyTeam.Draw();
            BattleSystem.instance.AllyTeam.AP++;
            foreach (BattleChar battleChar in BattleSystem.instance.EnemyList)
            {
                if (battleChar != this.BChar)
                {
                    //List<BattleChar> list1 = new List<BattleChar>();
                    //Skill skill = Skill.TempSkill("S_Koakuma_Boss_P", battleChar, battleChar.MyTeam);
                    //list1.AddRange((battleChar as BattleEnemy).Ai.TargetSelect(skill));
                    //BattleSystem.instance.EnemyCastEnqueue(battleChar as BattleEnemy, skill, list1, BattleSystem.instance.AllyTeam.TurnActionNum + 2);
                    BattleSystem.DelayInput(BasicMethods.CustomMethods.AddSkillToEnemyQueue("S_Koakuma_Boss_P", battleChar, battleChar as BattleEnemy, 2));
                }
            }
        }
    }
}