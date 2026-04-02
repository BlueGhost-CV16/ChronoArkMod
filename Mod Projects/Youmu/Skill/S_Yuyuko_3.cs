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
namespace Youmu
{
	/// <summary>
	/// 灵符「无寿之梦」
	/// </summary>
    public class S_Yuyuko_3:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.EnemyPreviewNoArrow = true;
        }
    }
}