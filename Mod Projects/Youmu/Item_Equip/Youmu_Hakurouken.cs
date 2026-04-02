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
	/// 白楼剑
	/// </summary>
    public class Youmu_Hakurouken:EquipBase, IP_DealDamage, IP_EnemyAwake//, IP_DamageChange_sumoperation
    {
        public override void Init()
        {
            base.Init();
            this.PlusPerStat.Damage = -10;
            this.PlusStat.HIT_DEBUFF = 20f;
        }
        //public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
        //{
        //    if (SkillD.Master == this.BChar && Target.Info.Ally != this.BChar.Info.Ally)
        //    {
        //        PlusDamage += 3;
        //    }
        //}
        public void DealDamage(BattleChar battleChar, int dmg, bool cri, bool dot)
        {
            if (!dot && !BattleSystem.instance.AllyTeam.AliveChars.Contains(battleChar))
            {
                battleChar.BuffAdd("B_Youmu_Hakurouken", this.BChar);
            }
        }
        public void EnemyAwake(BattleChar Enemy)
        {
            Enemy.BuffAdd("B_Youmu_Hakurouken_T", this.BChar);
        }
    }
}