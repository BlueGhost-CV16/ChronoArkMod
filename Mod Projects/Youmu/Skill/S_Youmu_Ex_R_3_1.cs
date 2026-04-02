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
	/// 人鬼「未来永劫斩」-二式
	/// </summary>
    public class S_Youmu_Ex_R_3_1:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            PlusSkillStat.Penetration = 100f;
        }
    }
}