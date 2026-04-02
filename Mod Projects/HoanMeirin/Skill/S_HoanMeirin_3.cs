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
namespace HoanMeirin
{
    /// <summary>
    /// 螺光步
    /// 蓄势：额外获得1层暴击率提升。
    /// </summary>
    public class S_HoanMeirin_3 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
            this.CanUseStun = true;
        }
        public override void FixedUpdate()
        {
            if (this.BChar.MyTeam.Skills.Find((Skill a) => a.Master == this.BChar && a != this.MySkill) == null &&
              this.BChar.MyTeam.Skills_Deck.Find((Skill a) => a.Master == this.BChar) != null)
            {
                base.SkillParticleOn();
            }
            else
            {
                base.SkillParticleOff();
            }
        }
        public override bool SkillTargetSelectExcept(Skill ExceptSkill)
        {
            return ExceptSkill.Master.IsLucy && base.SkillTargetSelectExcept(ExceptSkill);
        }
        public override void SkillTargetSingle(List<Skill> Targets)
        {
            base.SkillTargetSingle(Targets);
            //bool Meirin_skill = false;
            Skill_Extended extended = new Skill_Extended();
            extended.CanUseStun = true;
            Targets[0].ExtendedAdd(new Extended_Lucy_0_1());
            Targets[0].ExtendedAdd(extended);
            foreach (Skill_Extended skill_Extended in Targets[0].AllExtendeds)
            {
                if (skill_Extended is Skill_Extended_HoanMeirin)
                {
                    //Meirin_skill = true;
                    Skill_Extended_HoanMeirin SE = skill_Extended as Skill_Extended_HoanMeirin;
                    if (!SE.HoanMeirin_Charged)
                    {
                        SE._HoanMeirinCharged();
                    }
                    //break;
                }
            }
            //if (!Meirin_skill)
            //{
            //    
            //}
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar.MyTeam.Skills.Find((Skill a) => a.Master == this.BChar && a != this.MySkill) == null &&
              this.BChar.MyTeam.Skills_Deck.Find((Skill a) => a.Master == this.BChar) != null)
            {
                this.BChar.MyTeam.ForceDraw(this.BChar.MyTeam.Skills_Deck.Find((Skill a) => a.Master == this.BChar));
            }
        }
    }
}