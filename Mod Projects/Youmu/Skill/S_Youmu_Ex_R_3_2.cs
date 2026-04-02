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
	/// 人鬼「未来永劫斩」-终式
	/// </summary>
    public class S_Youmu_Ex_R_3_2:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            PlusSkillStat.Penetration = 100f;
        }
        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            //if (BattleSystem.instance != null)
            //{
            //    foreach (CastingSkill item in BattleSystem.instance.EnemyCastSkills)
            //    {
            //        if (item.skill.Master == hit)
            //        {
            //            if (hit is BattleEnemy && (hit as BattleEnemy).Boss)
            //            {
            //                hit.BuffAdd("B_Youmu_Limit_Boss", this.BChar, false, 0, false, -1, false);
            //            }
            //            else
            //            {
            //                hit.BuffAdd("B_Youmu_Limit", this.BChar, false, 0, false, -1, false);
            //            }
            //            break;
            //        }
            //    }
            //    if (this.BChar.BuffFind("B_Youmu_SC", true))
            //    {
            //        this.BChar.BuffRemove("B_Youmu_SC", true);
            //    }
            //}
        }
    }
}