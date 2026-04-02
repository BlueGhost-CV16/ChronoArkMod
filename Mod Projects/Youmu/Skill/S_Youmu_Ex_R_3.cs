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
    /// 人鬼「未来永劫斩」
    /// 无视防御。
    /// 先造成一次40%的伤害，再造成16次10%的伤害，最后造成一次300%倍率的伤害。
    /// 释放结束后，如果敌人仍有行动，强制使敌人陷入保护结界。
    /// </summary>
    public class S_Youmu_Ex_R_3 : S_Youmu_R_3
    {
        //bool used = false;
        public override string DescExtended(string desc)
        {
            if (BattleSystem.instance != null)
            {
                return base.DescExtended(desc)?.Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, new GDESkillData("S_Youmu_Ex_R_3_0").Effect_Target.DMG_Per)).ToString()).
                  Replace("&b", ((int)Misc.PerToNum(BChar.GetStat.atk, new GDESkillData("S_Youmu_Ex_R_3_1").Effect_Target.DMG_Per)).ToString()).
                  Replace("&c", ((int)Misc.PerToNum(BChar.GetStat.atk, new GDESkillData("S_Youmu_Ex_R_3_2").Effect_Target.DMG_Per)).ToString());
            }
            return base.DescExtended(desc)?.Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, 60f)).ToString()).
                  Replace("&b", ((int)Misc.PerToNum(BChar.GetStat.atk, 29f)).ToString()).
                  Replace("&c", ((int)Misc.PerToNum(BChar.GetStat.atk, 500f)).ToString());
        }
        public override bool Terms()
        {
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_R_3" && BattleSystem.instance != null)
            {
                return EX_ability_Youmu.CheckCard(5, this.BChar);
            }
            return true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            MySkill.MySkill.Effect_Target.Buffs.Clear();
            this.TargetBuff.Clear();
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_R_3")
            {
                //EX_ability_Youmu.SpellCardChange(5, this.BChar);
                this.BChar.BuffAdd("B_Youmu_SC", this.BChar);
                //used = true;
                this.MySkill.MySkill.Effect_Target.DMG_Per = 0;
                this.SkillBasePlus.Target_BaseDMG = 0;
                //foreach (Skill_Extended allExtended in MySkill.AllExtendeds)
                //{
                //    foreach (string item in MySkill.MySkill.SkillExtended)
                //    {
                //        if (item.Contains(allExtended.Name))
                //        {
                //            allExtended.SelfDestroy();
                //        }
                //    }
                //}
                MasterAudio.PlaySound("S_Youmu_Ex_R_3");
                BattleSystem.DelayInput(Effect(Targets));
                BattleSystem.DelayInputAfter(Remove(Targets));
            }
        }
        public IEnumerator Effect(List<BattleChar> Targets)
        {
            Skill skill = Skill.TempSkill("S_Youmu_Ex_R_3_0", this.BChar, this.BChar.MyTeam);
            skill.FreeUse = true;
            skill.PlusHit = true;
            Skill skill2 = Skill.TempSkill("S_Youmu_Ex_R_3_1", this.BChar, this.BChar.MyTeam);
            skill2.FreeUse = true;
            skill2.PlusHit = true;
            Skill skill3 = Skill.TempSkill("S_Youmu_Ex_R_3_2", this.BChar, this.BChar.MyTeam);
            skill3.FreeUse = true;
            foreach (Skill_Extended allExtended in MySkill.AllExtendeds)
            {
                foreach (string item in MySkill.MySkill.SkillExtended)
                {
                    if (item.Contains(allExtended.Name))
                    {
                        skill3.ExtendedAdd(item);
                    }
                }
            }
            //foreach (Skill_Extended skill_Extended in this.MySkill.AllExtendeds)
            //{
            //    skill.ExtendedAdd(skill_Extended);
            //    skill2.ExtendedAdd(skill_Extended);
            //    skill3.ExtendedAdd(skill_Extended);
            //}
            if (!Targets[0].IsDead)
            {
                BChar.ParticleOut(this.MySkill, skill, Targets[0]);
            }
            else if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
            {
                BChar.ParticleOut(this.MySkill, skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
            }
            //this.BChar.UseSkill(skill, Targets);
            yield return new WaitForSecondsRealtime(1f);
            for (int i = 0; i < 16; i++)
            {
                if (!Targets[0].IsDead)
                {
                    BChar.ParticleOut(this.MySkill, skill2, Targets[0]);
                }
                else if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
                {
                    BChar.ParticleOut(this.MySkill, skill2, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
                }
                //this.BChar.UseSkill(skill2, Targets);
                yield return new WaitForSecondsRealtime(0.1f);
            }
            yield return new WaitForSecondsRealtime(0.5f);
            if (!Targets[0].IsDead)
            {
                BChar.ParticleOut(this.MySkill, skill3, Targets[0]);
            }
            else if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
            {
                BChar.ParticleOut(this.MySkill, skill3, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
            }
            //this.BChar.UseSkill(skill3, Targets);
            //yield return new WaitForSecondsRealtime(4f);
            //foreach(BattleChar b in Targets)
            //{
            //    b.BuffAdd("B_Youmu_Limit", this.BChar, false, 999, false, -1, false);
            //}
            //if (this.BChar.BuffFind("B_Youmu_SC", true))
            //{
            //    this.BChar.BuffRemove("B_Youmu_SC", true);
            //}
            this.MySkill.MySkill.Effect_Target.DMG_Per = 1024;
            yield break;
        }
        public IEnumerator Remove(List<BattleChar> Targets)
        {
            yield return null;
            if (!Targets[0].IsDead)
            {
                foreach (CastingSkill item in BattleSystem.instance.EnemyCastSkills)
                {
                    if (item.skill.Master == Targets[0])
                    {
                        if (Targets[0] is BattleEnemy && (Targets[0] as BattleEnemy).Boss)
                        {
                            Targets[0].BuffAdd("B_Youmu_Limit_Boss", this.BChar, false, 0, false, -1, false);
                            break;
                        }
                        else
                        {
                            Targets[0].BuffAdd("B_Youmu_Limit", this.BChar, false, 0, false, -1, false);
                            break;
                        }
                    }
                }
            }
            //EX_ability_Youmu.SpellCardChange(5, this.BChar);
            BattleSystem.DelayInput(UseSuperCard(this.BChar, 5));
            //Debug.Log("符卡释放结束");
            if (this.BChar.BuffFind("B_Youmu_SC", true))
            {
                this.BChar.BuffRemove("B_Youmu_SC", true);
            }
            yield break;
        }
        //public new int Fixed_count = 0;
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    this.Fixed_count += 1;
        //    if (this.Fixed_count >= 12 && BattleSystem.instance != null)
        //    {
        //        this.Fixed_count = 0;
        //        if (!used)
        //        {
        //            //this.PlusSkillStat.atk = 0;
        //            this.SkillBasePlus.Target_BaseDMG = (int)Misc.PerToNum(BChar.GetStat.atk, new GDESkillData("S_Youmu_Ex_R_3_0").Effect_Target.DMG_Per)
        //            + 16 * (int)Misc.PerToNum(BChar.GetStat.atk, new GDESkillData("S_Youmu_Ex_R_3_1").Effect_Target.DMG_Per)
        //            + (int)Misc.PerToNum(BChar.GetStat.atk, new GDESkillData("S_Youmu_Ex_R_3_2").Effect_Target.DMG_Per);
        //        }
        //    }
        //}
    }
}