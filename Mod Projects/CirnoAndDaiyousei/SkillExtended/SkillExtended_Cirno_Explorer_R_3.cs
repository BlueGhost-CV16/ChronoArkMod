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
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 不懈探索
	/// </summary>
    public class SkillExtended_Cirno_Explorer_R_3:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.APChange = -1;
        }
    }
}