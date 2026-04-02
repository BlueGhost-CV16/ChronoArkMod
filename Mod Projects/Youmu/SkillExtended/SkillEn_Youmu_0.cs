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
namespace Youmu
{
    /// <summary>
    /// 使用时，消耗妖梦1层符卡层数，抽1张牌，恢复1点费用。
    /// </summary>
    public class SkillEn_Youmu_0:Skill_Extended, IP_SCUpdate
    {
        public override void Init()
        {
            base.Init();
            SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
            //if (this.BChar.BuffFind("B_Youmu_P"))
            //{
            //    this.SCUpdate(this.BChar, this.BChar.BuffReturn("B_Youmu_P"));
            //}
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
            {
                if (battleAlly.Info.KeyData == "Youmu")
                {
                    if (EX_ability_Youmu.CheckCard(1, battleAlly))
                    {
                        EX_ability_Youmu.SpellCardChange(-1, battleAlly);
                        //BattleSystem.instance.AllyTeam.Draw(1);
                        BattleSystem.instance.AllyTeam.AP += 1;
                        Skill skill = Skill.TempSkill("S_Youmu_0", battleAlly, null);
                        skill.isExcept = true;
                        BattleSystem.instance.AllyTeam.Add(skill, true);
                    }
                }
            }
        }
        //public int Fixed_count = 0;
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    this.Fixed_count += 1;
        //    if (this.Fixed_count >= 12 && BattleSystem.instance != null)
        //    {
        //        this.Fixed_count = 0;
        //        foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
        //        {
        //            if (battleAlly.Info.KeyData == "Youmu")
        //            {
        //                if (EX_ability_Youmu.CheckCard(1, battleAlly))
        //                {
        //                    SkillParticleOn();
        //                }
        //                else
        //                {
        //                    SkillParticleOff();
        //                }
        //            }
        //        }
        //    }
        //}
        public void SCUpdate(BattleChar BuffMaster, Buff MainBuff)
        {
            if (BattleSystem.instance != null && this.MySkill.GetIsSkillinHand)
            {
                foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
                {
                    if (battleAlly.Info.KeyData == "Youmu")
                    {
                        if (EX_ability_Youmu.CheckCard(1, battleAlly))
                        {
                            SkillParticleOn();
                        }
                        else
                        {
                            SkillParticleOff();
                        }
                    }
                }
            }
        }
        public override bool CanSkillEnforce(Skill MainSkill)
        {
            return MainSkill.AP >= 1;
        }
    }
}