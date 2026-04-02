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
using NLog.Targets;
namespace Koakuma
{
    /// <summary>
    /// 魔法「杰克爆弹」
    /// 倒计时期间，每使用一个费用消耗为0的技能，魔力2：立即向随机敌人释放该技能的复制。
    /// </summary>
    public class S_Koakuma_7_0 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
        }
    }
}