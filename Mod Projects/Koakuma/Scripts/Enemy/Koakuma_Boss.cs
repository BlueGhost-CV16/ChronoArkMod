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
	/// 孤高的恶魔剑士
	/// </summary>
    public class Koakuma_Boss : AI
    {
        public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
        {
            if (BChar?.SkillQueue?.Count > 0 && BChar?.SkillQueue?.Find((CastingSkill a) => a.skill.MySkill.KeyID == "S_Koakuma_Boss_13") == null)
            {
                return BChar.SkillQueue[BChar.SkillQueue.Count - 1].CastSpeed + 2;
            }
            return base.SpeedChange(skill, ActionCount, OriginSpeed);
        }
        public override Skill SkillSelect(int ActionCount)
        {
            //if (this.BChar.BuffFind("B_Koakuma_Boss_Library"))
            //{
            //    return null;
            //}
            int turn = BattleSystem.instance.TurnNum;
            int fog = BattleSystem.instance.FogTurn;
            if (turn <= fog - 5)
            {
                switch (ActionCount)
                {
                    case 0:
                        Debug.Log("第1次行动:5个通常行动随机释放");
                        return this.BChar.Skills.Take(5).ToList().Random(this.BChar.GetRandomClass().SkillSelect);
                    case 1:
                        Debug.Log("第2次行动:5个特殊行动随机释放");
                        return this.BChar.Skills.Skip(5).Take(5).ToList().Random(this.BChar.GetRandomClass().SkillSelect);
                    default:
                        Debug.Log("其余行动:5个通常行动随机释放");
                        return this.BChar.Skills.Take(5).ToList().Random(this.BChar.GetRandomClass().SkillSelect);
                }
            }
            else if (turn < fog - 1)
            {
                Debug.Log("特殊行动:「不止的尾声」");
                return this.BChar.Skills[10];
            }
            else
            {
                if (BChar?.SkillQueue?.Find((CastingSkill a) => a.skill.MySkill.KeyID != "S_Koakuma_Boss_P") == null)
                {
                    Debug.Log("特殊行动:「击落苍天的附页」");
                    return this.BChar.Skills[11];
                }
                else
                {
                    Debug.Log("行动：无行动");
                    return null;
                }
            }
        }
    }
}