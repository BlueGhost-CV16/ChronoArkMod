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
    /// 气符「地龙天龙脚」
    /// 基于暴击率和额外暴击伤害，额外造成&a点伤害。
    /// </summary>
    public class S_HoanMeirin_Ex_8 : Skill_Extended_HoanMeirin
    {
        //private int PlusDamage = 0;
        //public override string DescExtended(string desc)
        //{
        //    return base.DescExtended(desc).Replace("&a", PlusDamage.ToString());
        //}
        //public override void Init()
        //{
        //    base.Init();
        //    PlusDamage = (int)((this.PlusSkillStat.cri + this.BChar.GetStat.PlusCriDmg + 100) * 0.015f * this.BChar.GetStat.atk);
        //    this.SkillBasePlus.Target_BaseDMG = PlusDamage;
        //}
        public override void HoanMeirinCharged()
        {
            base.HoanMeirinCharged();
            base.HoanMeirin_Charged = false;
            this.SkillParticleOff();
            SkillChange("S_HoanMeirin_8");
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            Skill lastSkill = BattleSystem.instance.BattleLogs.getLastSkill(false, false, (BattleLog log) => log.WhoUse.Info.Ally &&
              !log.WhoUse.IsDead/* && log.isUsedinHand*/ && !log.WhoUse.IsLucyNoC && !log.WhoUse.Dummy, (Skill skill) => !skill.FreeUse && !skill.MySkill.Rare && skill.MySkill.KeyID != "S_HoanMeirin_Ex_8");
            if (lastSkill != null)
            {
                BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(this.BChar, lastSkill.CloneSkill(true, this.BChar), false, false, false));
            }
        }
    }
}