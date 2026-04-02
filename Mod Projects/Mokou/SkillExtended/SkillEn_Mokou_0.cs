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
namespace Mokou
{
	/// <summary>
	/// 过热：2——抽1回1
	/// </summary>
    public class SkillEn_Mokou_0:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_MissChain_Ex_P).Particle_Path;
            this.OnePassive = true;
        }
        public int checkCount = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            checkCount += 1;
            if (checkCount >= 12)
            {
                checkCount = 0;
                foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
                {
                    if (battleAlly.Info.KeyData == "Mokou")
                    {
                        if (EX_ability_Mokou.CheckEXburn(2, battleAlly))
                        {
                            base.SkillParticleOn();
                        }
                        else
                        {
                            base.SkillParticleOff();
                        }
                    }
                }
            }
        }
        public override bool CanSkillEnforce(Skill MainSkill)
        {
            return MainSkill.AP >= 1;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
            {
                if (battleAlly.Info.KeyData == "Mokou")
                {
                    if (EX_ability_Mokou.CheckEXburn(2, battleAlly))
                    {
                        EX_ability_Mokou.UseEXburn(2, battleAlly);
                        BattleSystem.instance.AllyTeam.Draw(1);
                        BattleSystem.instance.AllyTeam.AP += 1;
                    }
                }
            }
        }
    }
}