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
namespace HoanMeirin
{
    /// <summary>
    /// 基于暴击率和额外暴击伤害，额外造成&a点伤害。
    /// </summary>
    public class S_HoanMeirin_8 : Skill_Extended_HoanMeirin
    {
        //private int PlusDamage = 0;
        //public override string DescExtended(string desc)
        //{
        //    return base.DescExtended(desc).Replace("&a", PlusDamage.ToString());
        //}
        public override bool Terms()
        {
            return this.BChar.BuffFind("B_HoanMeirin_P");
        }
        public override void Init()
        {
            base.Init();
            this.CanUseStun = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar.MyTeam.Skills_Deck.Find((Skill a) => a.Master == this.BChar) != null)
            {
                this.BChar.MyTeam.ForceDraw(this.BChar.MyTeam.Skills_Deck.Find((Skill a) => a.Master == this.BChar));
            }
            //this.BChar.MyTeam.CharacterDraw(this.BChar);
        }
        public override void HoanMeirinCharged()
        {
            base.HoanMeirinCharged();
            base.HoanMeirin_Charged = false;
            this.SkillParticleOff();
            SkillChange("S_HoanMeirin_Ex_8");
        }
    }
}