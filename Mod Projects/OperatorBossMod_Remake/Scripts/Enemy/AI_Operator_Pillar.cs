using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Policy;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

namespace OperatorBossMod_Remake
{
    public class AI_Operator_Pillar : AI
    {
        public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
        {
            return 99 + ActionCount;
        }
        public override Skill SkillSelect(int ActionCount)
        {
            if (this.BChar.GetStat.invincibility)
            {
                return null;
            }
            //if (ActionCount == 1 && Misc.RandomPer(100, 50))
            //{
            //    return null;
            //}
            //if (ActionCount == 1 && RandomManager.RandomPer(this.BChar.GetRandomClass().SkillSelect, 100, 50))
            //{
            //    return null;
            //}
            return base.SkillSelect(ActionCount);
        }
    }
}

