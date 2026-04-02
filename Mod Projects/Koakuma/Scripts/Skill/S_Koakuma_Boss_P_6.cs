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
    /// 「黑珍珠的求爱信号」
    /// 若指向的目标本回合有行动，复制其中一个行动并追加于两个倒计时之后释放，否则于两个倒计时之后释放「谜之魔法书」。
    /// </summary>
    public class S_Koakuma_Boss_P_6 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInputAfter(this.Del(Targets));
        }
        private IEnumerator Del(List<BattleChar> Targets)
        {
            //List<BattleChar> list = new List<BattleChar>();
            Skill skill = Skill.TempSkill("S_Koakuma_Boss_P", Targets[0], Targets[0].MyTeam);
            int num = 2;
            if ((Targets[0] as BattleEnemy)?.SkillQueue?.Count > 0 && (Targets[0] as BattleEnemy).SkillQueue.Find((CastingSkill a) => a.skill.MySkill.KeyID != "S_Koakuma_Boss_P_6" && a.skill.MySkill.KeyID == "S_Koakuma_Boss_12") != null)
            {
                List<CastingSkill> skilllist = (Targets[0] as BattleEnemy).SkillQueue;
                skilllist.RemoveAll((CastingSkill a) => a.skill.MySkill.KeyID == "S_Koakuma_Boss_P_6" || a.skill.MySkill.KeyID == "S_Koakuma_Boss_12" || a.CastSpeed > 19);
                num += skilllist[skilllist.Count - 1].CastSpeed;
                CastingSkill castingSkill = skilllist.Random(Targets[0].GetRandomClass().SkillSelect);
                skill = castingSkill.skill;
            }
            //list.AddRange((Targets[0] as BattleEnemy).Ai.TargetSelect(skill));
            //BattleSystem.instance.EnemyCastEnqueue(Targets[0] as BattleEnemy, skill, list, num);
            BattleSystem.DelayInput(BasicMethods.CustomMethods.AddSkillToEnemyQueue(skill.MySkill.KeyID, Targets[0], Targets[0] as BattleEnemy, num));
            yield break;
        }
    }
}