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
	/// 希望反击
	/// </summary>
    public class S_Daiyousei_Hope_P_0:Skill_Extended
    {
        //public override void Init()
        //{
        //    base.Init();
        //    if (this.BChar.BuffFind("B_Daiyousei_Hope_0"))
        //    {
        //        SkillBasePlus.Target_BaseDMG = (int)(this.BChar.GetStat.atk * 0.1f * this.BChar.BuffReturn("B_Daiyousei_Hope_0")?.StackNum);
        //    }
        //    else
        //    {
        //        SkillBasePlus.Target_BaseDMG = 0;
        //    }
        //}
        //public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        //{
        //    base.SkillUseSingle(SkillD, Targets);
        //    if (this.BChar.BuffFind("B_Daiyousei_Hope_0"))
        //    {
        //        SkillBasePlus.Target_BaseDMG = (int)(this.BChar.GetStat.atk * 0.1f * this.BChar.BuffReturn("B_Daiyousei_Hope_0")?.StackNum);
        //    }
        //    else
        //    {
        //        SkillBasePlus.Target_BaseDMG = 0;
        //    }
        //}
        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            if (this.BChar.BuffFind("B_Daiyousei_Hope_R_3"))
            {
                this.BChar.Heal(this.BChar, DMG / 2, this.BChar.GetCri(), false, new BattleChar.ChineHeal());
            }
        }
    }
}