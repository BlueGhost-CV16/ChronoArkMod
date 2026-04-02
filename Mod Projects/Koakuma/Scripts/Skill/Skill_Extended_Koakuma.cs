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
	/// <summary>
	/// 小恶魔-技能基类
	/// 
	/// 
	/// </summary>
    public class Skill_Extended_Koakuma : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Priest_Ex_P).Particle_Path;
        }
        public void _KoakumaReaded()
        {
            Koakuma_Readed = true;
            this.SkillParticleOn();
            this.KoakumaReaded();
        }
        public virtual void KoakumaReaded()
        {
        }
        public bool Koakuma_Readed = false;
    }
}