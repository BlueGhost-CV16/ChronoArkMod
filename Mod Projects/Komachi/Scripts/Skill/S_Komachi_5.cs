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
namespace Komachi
{
	/// <summary>
	/// 舟符「宛若河流般」
	/// 如果仅有1个目标，额外造成攻击力的50%的伤害。
	/// 距离5-8：向命中的所有敌人施加随机怨灵减益。
	/// </summary>
    public class S_Komachi_5 : Skill_Extended_Komachi
    {
        public override void Init()
        {
            base.Init();
            base.Distance_Left = 5;
            base.Distance_Right = 8;
        }
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", ((int)(this.BChar.GetStat.atk * 0.5f)).ToString());
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            this.SkillBasePlus.Target_BaseDMG = 0;
            if (Targets.Count == 1)
            {
                this.SkillBasePlus.Target_BaseDMG = (int)(this.BChar.GetStat.atk * 0.5f);
            }
            if (base.Distance_Changed)
            {
                foreach (BattleChar b in BattleSystem.instance.EnemyTeam.AliveChars)
                {
                    b.BuffAdd_Komachi(this.BChar);
                }
            }
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (this.BChar.BattleInfo.EnemyList.Count == 1)
            {
                this.SkillBasePlus.Target_BaseDMG = (int)(this.BChar.GetStat.atk * 0.5f);
                return;
            }
            this.SkillBasePlus.Target_BaseDMG = 0;
        }
        //public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        //{
        //    base.AttackEffectSingle(hit, SP, DMG, Heal);
        //    hit.BuffAdd_Komachi(this.BChar);
        //}
    }
}