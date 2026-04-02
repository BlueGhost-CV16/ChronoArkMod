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
using BasicMethods;
namespace Koakuma
{
    public class SE_Koakuma_Ethereal : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.MySkill.AutoDelete = 2;
            this.MySkill.MySkill.AddCustomKeywords("NoExceptDeck");
        }
    }
}