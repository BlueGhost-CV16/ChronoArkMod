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
namespace OperatorBossMod_Remake
{
    /// <summary>
    /// 时空核心
    /// </summary>
    public class Operator_TimeCore : AI
    {
        public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
        {
            return 6;
        }
    }
}