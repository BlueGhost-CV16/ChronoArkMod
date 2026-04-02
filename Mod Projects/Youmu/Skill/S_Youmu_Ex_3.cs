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
	/// 奥义「西行春风斩」
	/// 重复释放一次本技能。
	/// 同时攻击除该目标外一个随机目标。
	/// 如果只攻击一个目标，本次攻击必定暴击。
	/// </summary>
    public class S_Youmu_Ex_3:S_Youmu_3
    {
        public override string DescExtended(string desc)
        {
            if (BattleSystem.instance != null)
            {
                return base.DescExtended(desc)?.Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, 150f)).ToString());
            }
            return base.DescExtended(desc)?.Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, 150f)).ToString());
        }
        public override bool Terms()
        {
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_3" && BattleSystem.instance != null)
            {
                return EX_ability_Youmu.CheckCard(2, this.BChar);
            }
            return true;
        }
        public override void Init()
        {
            base.Init();
            SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_3")
            {
                //EX_ability_Youmu.SpellCardChange(2, this.BChar);
                //Debug.Log("使用了符卡");
                this.BChar.BuffAdd("B_Youmu_SC", this.BChar);
                //base.SkillUseSingle(SkillD, Targets);
                List<BattleChar> list = new List<BattleChar>();
                list.AddRange(BattleSystem.instance.EnemyTeam.AliveChars);
                list.Remove(Targets[0]);
                if (list.Count >= 1)
                {
                    list = list.OrderBy((BattleChar x) => x.HP).ToList();
                    Targets.Add(list[0]);
                    //Targets.Add(BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main));
                }
                Off();
                if (Targets.Count == 1)
                {
                    On();
                }
                BattleSystem.DelayInput(Plushit(Targets));
                BattleSystem.DelayInputAfter(Remove());
            }
        }
        //public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        //{
        //    this.BChar.BuffAdd("B_Youmu_SC", this.BChar);
        //}
        public IEnumerator Plushit(List<BattleChar> Targets)
        {
            yield return new WaitForSecondsRealtime(0.1f);
            if (!Targets[0].IsDead)
            {
                if (BattleSystem.instance.EnemyTeam.AliveChars.Count > 1)
                {
                    BChar.ParticleOut(MySkill, MySkill, Targets[0]);
                    List<BattleChar> list = new List<BattleChar>();
                    list.AddRange(BattleSystem.instance.EnemyTeam.AliveChars);
                    list?.Remove(Targets[0]);
                    if (list.Count >= 1)
                    {
                        list = list.OrderBy((BattleChar x) => x.HP).ToList();
                        BChar.ParticleOut(MySkill, MySkill, list[0]);
                        //Targets.Add(BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main));
                    }
                }
                else
                {
                    On();
                    BChar.ParticleOut(MySkill, MySkill, Targets[0]);
                }
            }
            else if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
            {
                List<BattleChar> list = new List<BattleChar>();
                list.AddRange(BattleSystem.instance.EnemyTeam.AliveChars);
                //list?.Remove(Targets[0]);
                if (list.Count > 1)
                {
                    BChar.ParticleOut(MySkill, MySkill, list[0]);
                    BChar.ParticleOut(MySkill, MySkill, list[1]);
                }
                else
                {
                    On();
                    BChar.ParticleOut(MySkill, MySkill, list[0]);
                    //BChar.ParticleOut(MySkill, MySkill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
                }
            }
        }
        public IEnumerator Remove()
        {
            yield return null;
            //EX_ability_Youmu.SpellCardChange(2, this.BChar);
            BattleSystem.DelayInput(UseSuperCard(this.BChar, 2));
            //Debug.Log("符卡释放结束");
            if (this.BChar.BuffFind("B_Youmu_SC", true))
            {
                this.BChar.BuffRemove("B_Youmu_SC", true);
            }
            yield break;
        }
        public new int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.Fixed_count += 1;
            if (this.Fixed_count >= 12 && BattleSystem.instance != null)
            {
                this.Fixed_count = 0;
                if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_3")
                {
                    if (BChar.BattleInfo.EnemyList.Count == 1)
                    {
                        SkillParticleOn();
                        On();
                    }
                    else
                    {
                        SkillParticleOff();
                        Off();
                    }
                }
            }
        }
        //public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        //{
        //    
        //}
    }
}