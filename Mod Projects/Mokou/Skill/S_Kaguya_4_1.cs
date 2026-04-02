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
namespace Mokou
{
	/// <summary>
	/// 限位星星弹
	/// 仅攻击所有未处于眩晕状态的敌人。
	/// </summary>
    public class S_Kaguya_4_1:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
        }
    }
}