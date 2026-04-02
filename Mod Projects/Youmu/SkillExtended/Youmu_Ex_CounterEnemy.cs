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
    public class Youmu_Ex_CounterEnemy : Skill_Extended, IP_SkillUse_User_After
    {
        public override void Init()
        {
            base.Init();
            SkillBasePlus.Target_BaseDMG = -(int)Misc.PerToNum(MySkill.TargetDamage, 100f);
            PlusSkillStat.Weak = true;
        }
        public void SkillUseAfter(Skill SkillD)
        {
            if (SkillD == MySkill)
            {
                SelfDestroy();
            }
        }
        //public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        //{
        //    this.SelfDestroy();
        //}
    }
}