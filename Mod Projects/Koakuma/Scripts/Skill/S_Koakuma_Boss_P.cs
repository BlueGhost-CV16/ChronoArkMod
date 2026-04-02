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
    /// 「谜之魔法书」
    /// 恢复1点法力值，随后以倒计时2的形式追加进行随机魔法书行动。
    /// </summary>
    public class S_Koakuma_Boss_P : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (BattleSystem.instance.AllyTeam.AP < BattleSystem.instance.AllyTeam.MAXAP)
            {
                BattleSystem.instance.AllyTeam.AP++;
            }
            BattleSystem.DelayInputAfter(this.Del());
            //foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills_Deck)
            //{
            //    if (skill.MySkill.KeyID == "S_Koakuma_P_0")
            //    {
            //        break;
            //    }
            //}
        }
        private IEnumerator Del()
        {
            //List<BattleChar> list = new List<BattleChar>();
            Skill skill = Skill.TempSkill(CustomMethods.MagicBook_EnemySkill.Random(this.BChar.GetRandomClass().SkillSelect), this.BChar, this.BChar.MyTeam);
            //list.AddRange((this.BChar as BattleEnemy).Ai.TargetSelect(skill));
            int num = 2;
            if ((BChar as BattleEnemy)?.SkillQueue?.Count > 0)
            {
                for (int i = (BChar as BattleEnemy).SkillQueue.Count; i > 0; i--)
                {
                    if ((BChar as BattleEnemy).SkillQueue[i - 1].skill.MySkill.KeyID != "S_Koakuma_Boss_12" && (BChar as BattleEnemy).SkillQueue[i - 1].CastSpeed <= 9)
                    {
                        num += (BChar as BattleEnemy).SkillQueue[(BChar as BattleEnemy).SkillQueue.Count - 1].CastSpeed;
                        break;
                    }
                }
            }
            //BattleSystem.instance.EnemyCastEnqueue(this.BChar as BattleEnemy, skill, list, num, false);
            BattleSystem.DelayInput(BasicMethods.CustomMethods.AddSkillToEnemyQueue(skill.MySkill.KeyID, BChar, BChar as BattleEnemy, num));
            yield break;
        }
    }
}