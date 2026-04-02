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
	/// 空观剑「六根清净斩」
	/// 倒计时内如果指向的敌方使用的技能的目标包括妖梦时，打断此技能，造成5次&a（攻击力100%）点伤害后造成1次&b（攻击力180%）点伤害。
	/// </summary>
    public class S_Youmu_Ex_R_2: S_Youmu_R_2//, IP_TargetedAlly
    {
        //private bool flag3;
        public override string DescExtended(string desc)
        {
            if (BattleSystem.instance != null)
            {
                return base.DescExtended(desc)?.Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, new GDESkillData("S_Youmu_Ex_R_2_0").Effect_Target.DMG_Per)).ToString()).
                  Replace("&b", ((int)Misc.PerToNum(BChar.GetStat.atk, new GDESkillData("S_Youmu_Ex_R_2_1").Effect_Target.DMG_Per)).ToString());
            }
            return base.DescExtended(desc)?.Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, 100f)).ToString()).
                  Replace("&b", ((int)Misc.PerToNum(BChar.GetStat.atk, 200f)).ToString());
        }
        public override bool Terms()
        {
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_R_2" && BattleSystem.instance != null)
            {
                return EX_ability_Youmu.CheckCard(5, this.BChar);
            }
            return true;
        }
        public override void Init()
        {
            CountingExtedned = true;
        }
        public override void SkillUseHand(BattleChar Target)
        {
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_R_2" && BattleSystem.instance != null)
            {
                //EX_ability_Youmu.SpellCardChange(5, this.BChar);
                BattleSystem.DelayInput(UseSuperCard(this.BChar, 5));
                //flag3 = false;
                BChar.BuffAdd("B_Youmu_Ex_R_2_S", BChar, hide: true);
                //BChar.BuffAdd("B_Youmu_R_2_S", Target);
                BChar.BuffAdd("B_Youmu_R_2_T", BChar, hide: true);
            }
        }
        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            if (BChar.BuffFind("B_Youmu_R_2_S"))
            {
                BChar.BuffRemove("B_Youmu_R_2_S");
            }
        }
        //public new IEnumerator WeakEnd(Skill Tempskill)
        //{
        //    Tempskill.ExtendedFind("Youmu_Ex_CounterEnemy").SelfDestroy();
        //    yield return null;
        //}
        //public new IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
        //{
        //    if (!this.flag3)
        //    {
        //        foreach (CastingSkill castSkill in BattleSystem.instance.CastSkills)
        //        {
        //            if (MySkill != castSkill.skill || !(castSkill.Target == Attacker))
        //            {
        //                continue;
        //            }
        //            BChar.BuffAdd("B_Youmu_R_2_T", BChar, hide: true);
        //            BChar.BuffRemove("B_Youmu_R_2_S");
        //            skill.ExtendedAdd(new Youmu_Ex_CounterEnemy());
        //            BattleSystem.DelayInputAfter(WeakEnd(skill));
        //            bool flag = false;
        //            this.flag3 = true;
        //            for (int i = 0; i < SaveTargets.Count; i++)
        //            {
        //                if (SaveTargets[i] == BChar)
        //                {
        //                    flag = true;
        //                    break;
        //                }
        //            }
        //            if (flag)
        //            {
        //                continue;
        //            }
        //            for (int j = 0; j < SaveTargets.Count; j++)
        //            {
        //                if (SaveTargets[j] != BChar)
        //                {
        //                    SaveTargets[j] = BChar;
        //                }
        //            }
        //        }
        //        foreach (CastingSkill item in BattleSystem.instance.SaveSkill)
        //        {
        //            if (MySkill != item.skill || !(item.Target == Attacker))
        //            {
        //                continue;
        //            }
        //            BChar.BuffAdd("B_Youmu_R_2_T", BChar, hide: true);
        //            BChar.BuffRemove("B_Youmu_R_2_S");
        //            skill.ExtendedAdd(new Youmu_Ex_CounterEnemy());
        //            BattleSystem.DelayInputAfter(WeakEnd(skill));
        //            bool flag2 = false;
        //            this.flag3 = true;
        //            for (int k = 0; k < SaveTargets.Count; k++)
        //            {
        //                if (SaveTargets[k] == BChar)
        //                {
        //                    flag2 = true;
        //                    break;
        //                }
        //            }
        //            if (flag2)
        //            {
        //                continue;
        //            }
        //            for (int l = 0; l < SaveTargets.Count; l++)
        //            {
        //                if (SaveTargets[l] != BChar)
        //                {
        //                    SaveTargets[l] = BChar;
        //                }
        //            }
        //        }
        //    }
        //    return null;
        //}
    }
}