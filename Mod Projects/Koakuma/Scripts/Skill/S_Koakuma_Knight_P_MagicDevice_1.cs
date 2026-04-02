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
using BasicMethods;
using NLog.Targets;
namespace Koakuma
{
    /// <summary>
    /// 碑鸣「天琴座镇魂曲」
    /// 放逐目标技能，召唤 1 个「亡灵之书」，并使其以倒计时 2 释放同名技能。
    /// </summary>
    public class S_Koakuma_Knight_P_MagicDevice_1 : Skill_Extended_Koakuma_Knight, IP_DamageChange
    {
        public override bool TargetHit(BattleChar Target)
        {
            return !(Target as BattleEnemy).istaunt;
        }
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", ((int)this.BChar.GetStat.atk).ToString());
        }
        public int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            Fixed_count++;
            if (Fixed_count >= 12)
            {
                Fixed_count = 0;
                this.SkillBasePlusPreview.Target_BaseDMG = (int)(this.BChar.GetStat.atk * ((this.BChar.MagicPower_Check(4) ? 1 : 0) + (base.Koakuma_Knight_Concerto ? 1 : 0)));
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            this.PlusSkillStat.Penetration = !(Targets[0] as BattleEnemy).istaunt ? 100f : 0f;
            this.SkillBasePlus.Target_BaseDMG = (int)(this.BChar.GetStat.atk * ((this.BChar.MagicPower_Change(-4) ? 1 : 0) + (base.Koakuma_Knight_Concerto ? 1 : 0)));
            base.SkillUseSingle(SkillD, Targets);
        }
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (!(Target as BattleEnemy).istaunt)
            {
                Cri = true;
            }
            return Damage;
        }
    }
}