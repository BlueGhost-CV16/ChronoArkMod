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
	/// 小恶魔剑士-技能基类
	/// 
	/// 
	/// </summary>
    public class Skill_Extended_Koakuma_Knight : Skill_Extended, IP_BuffAddAfter, IP_SkillUse_Team
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Priest_Ex_P).Particle_Path;
        }
        void BuffCheck()
        {
            if (this.BChar.BuffFind("B_Koakuma_Knight_P"))
            {
                base.SkillParticleOn();
                Koakuma_Knight_Concerto = true;
            }
            else
            {
                base.SkillParticleOff();
                Koakuma_Knight_Concerto = false;
            }
        }
        public override void HandInit()
        {
            base.HandInit();
            BuffCheck();
        }
        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            BuffCheck();
        }
        public void SkillUseTeam(Skill skill)
        {
            BuffCheck();
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BuffCheck();
            if (Koakuma_Knight_Concerto)
            {
                Koakuma_KnightConcerto();
            }
            else
            {
                Koakuma_KnightUnConcerto();
            }
        }
        public virtual void Koakuma_KnightConcerto()
        {
            this.Concerto_Clear();
        }
        public virtual void Koakuma_KnightUnConcerto()
        {
        }
        public void Concerto_Clear()
        {
            this.BChar.BuffRemove("B_Koakuma_Knight_P");
            base.SkillParticleOff();
            Koakuma_Knight_Concerto = false;
        }
        public bool Koakuma_Knight_Concerto = false;
    }
}