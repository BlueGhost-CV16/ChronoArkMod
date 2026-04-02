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
using NLog.Targets;
namespace Youmu
{
    /// <summary>
    /// 弦月斩
    /// 如果这张卡在本场战斗已经使用过了，重复释放一次。
    /// </summary>
    public class S_Youmu_4 : SkillExtended_Youmu
    {
        public override void Init()
        {
            base.Init();
            SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
        }
        public int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.Fixed_count += 1;
            if (this.Fixed_count >= 12 && BattleSystem.instance != null)
            {
                this.Fixed_count = 0;
                if (BattleSystem.instance.GetBattleValue<BV_Youmu_Moon_EX>() != null)
                {
                    SkillParticleOn();
                }else
                {
                    SkillParticleOff();
                }
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (BattleSystem.instance.GetBattleValue<BV_Youmu_Moon_EX>() != null)
            {
                BattleSystem.DelayInput(Plushit(Targets));
            }
            else
            {
                BattleSystem.instance.BattleValues.Add(new BV_Youmu_Moon_EX());
                //BattleSystem.instance.AllyTeam.CharacterDraw(this.BChar);
            }
        }
        public IEnumerator Plushit(List<BattleChar> Targets)
        {
            yield return new WaitForSecondsRealtime(0.1f);
            if (!Targets[0].IsDead)
            {
                BChar.ParticleOut(MySkill, MySkill, Targets[0]);
            }
            else if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
            {
                BChar.ParticleOut(MySkill, MySkill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
            }
        }
    }
}