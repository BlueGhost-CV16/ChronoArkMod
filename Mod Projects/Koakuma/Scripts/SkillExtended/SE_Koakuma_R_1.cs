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
using Spine;
namespace Koakuma
{
    public class SE_Koakuma_R_1 : Skill_Extended
    {
        public int Used_Num = 1;
        public override void Init()
        {
            base.Init();
            this.MySkill.isExcept = true;
            this.MySkill.AP = Used_Num;
            this.MySkill.AutoDelete = 1;
        }
        //public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        //{
        //    this.SelfDestroy();
        //}
    }
}