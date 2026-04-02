using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

namespace OperatorBossMod_Remake
{
    public class AI_Operator_Phase3Ex : AI
    {
        public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
        {
            return 4;
        }
    }
}

