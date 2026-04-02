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
    public class S_Koakuma_Knight_P_MagicDevice_5 : Skill_Extended_Koakuma_Knight
    {
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", ((int)(this.BChar.GetStat.reg * 0.77)).ToString());
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (base.Koakuma_Knight_Concerto)
            {
                foreach (BattleChar b in Targets)
                {
                    foreach (Buff buff in b.GetBuffs(BattleChar.GETBUFFTYPE.DOT, true, false))
                    {
                        buff?.SelfDestroy();
                    }
                }
            }
            base.SkillUseSingle(SkillD, Targets);
            this.IsHeal = true;
            if (this.BChar.MagicPower_Change(-4))
            {
                this.MySkill.MySkill.Effect_Target.HEAL_Per = 77;
            }
            else
            {
                this.MySkill.MySkill.Effect_Target.HEAL_Per = 0;
            }
            int num = 0;
            foreach (BattleChar b in Targets)
            {
                b.Recovery = b.GetStat.maxhp;
                if (b.HP > 1)
                {
                    num++;
                }
                b.HP = 1;
            }
            if (num > 3)
            {
                //for (int i = 0; i < num / 2; i++)
                //{
                    AllySummon.NewGhostBook(this.BChar);
                //}
            }
        }
    }
}