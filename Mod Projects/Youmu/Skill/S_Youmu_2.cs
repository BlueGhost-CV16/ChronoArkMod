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
	/// 心抄斩
	/// 同时攻击与目标嘲讽状态相同的目标。
	/// 命中后使目标行动倒计时加1。
	/// </summary>
    public class S_Youmu_2: SkillExtended_Youmu, IP_SCUpdate//, IP_ParticleOut_Before
    {
        public override void Init()
        {
            base.Init();
            //if (this.BChar.BuffFind("B_Youmu_P"))
            //{
            //    this.SCUpdate(this.BChar, this.BChar.BuffReturn("B_Youmu_P"));
            //}
        }
        //public int buffCount_L = 0;
        //public int buffCount_N = 0;
        //public int Fixed_count = 0;
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    this.Fixed_count += 1;
        //    if (this.Fixed_count >= 12)
        //    {
        //        this.Fixed_count = 0;
        //        if (this.BChar.BuffFind("B_Youmu_P"))
        //        {
        //            this.buffCount_N = this.BChar.BuffReturn("B_Youmu_P").StackNum;
        //        }
        //        else
        //        {
        //            this.buffCount_N = 0;
        //        }
        //        if (buffCount_N != buffCount_L && !this.MySkill.BasicSkill && !this.MySkill.isExcept && BattleSystem.instance != null && !this.MySkill.IsNowCounting)
        //        {
        //            //Debug.Log("符卡层数:" + this.buffCount_N);
        //            foreach (string card in YoumuCard)
        //            {
        //                if (this.MySkill.MySkill.KeyID == card)
        //                {
        //                    if (this.MySkill.MySkill.KeyID == "S_Youmu_2")
        //                    {
        //                        if (this.buffCount_N >= 3)
        //                        {
        //                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                            UnityEngine.Object.Destroy(obj, 1f);
        //                            SkillChange("S_Youmu_Ex_2");
        //                            //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
        //                            break;
        //                        }
        //                    }
        //                    else if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_2")
        //                    {
        //                        if (this.buffCount_N < 3)
        //                        {
        //                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                            UnityEngine.Object.Destroy(obj, 1f);
        //                            SkillChange("S_Youmu_2");
        //                            //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
        //                            break;
        //                        }
        //                    }
        //                    break;
        //                }
        //            }
        //        }
        //        if (this.BChar.BuffFind("B_Youmu_P"))
        //        {
        //            this.buffCount_L = this.BChar.BuffReturn("B_Youmu_P").StackNum;
        //        }
        //        else
        //        {
        //            this.buffCount_L = 0;
        //        }
        //        //Debug.Log("当前符卡为" + this.oldSkill);
        //    }
        //}
        public void SCUpdate(BattleChar BuffMaster, Buff MainBuff)
        {
            if (!this.MySkill.BasicSkill && !this.MySkill.isExcept && BattleSystem.instance != null && !this.MySkill.IsNowCounting)
            {
                //Debug.Log("符卡层数:" + this.buffCount_N);
                if (YoumuCard.Contains<string>(this.MySkill.MySkill.KeyID))
                {
                    if (this.MySkill.MySkill.KeyID == "S_Youmu_2" && (MainBuff as B_Youmu_P).Spell_Card >= 2)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_Ex_2");
                        //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                    }
                    else if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_2" && (MainBuff as B_Youmu_P).Spell_Card < 2)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_2");
                        //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                    }
                }
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.MySkill.MySkill.KeyID == "S_Youmu_2")
            {
                if (SkillD.ExtendedFind<SE_Youmu_2>() == null)
                {
                    Skill skill = Skill.TempSkill("S_Youmu_2", this.BChar, this.BChar.MyTeam);
                    skill.isExcept = true;
                    skill.NotCount = true;
                    skill.AutoDelete = 1;
                    skill.ExtendedAdd_Battle("SE_Youmu_2");
                    BattleSystem.instance.AllyTeam.Add(skill, true);
                }
            }
        }
        //public void ParticleOut_Before(Skill SkillD, List<BattleChar> Targets)
        //{
        //    if (SkillD == this.MySkill)
        //    {
        //        int num = 1;
        //        if (Targets[0].Info.KeyData == GDEItemKeys.Enemy_S2_MainBoss_1_0 || Targets[0].Info.KeyData == GDEItemKeys.Enemy_S2_MainBoss_1_1)
        //        {
        //            foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
        //            {
        //                foreach (CastingSkill item in enemy.SkillQueue)
        //                {
        //                    item._CastSpeed += num;
        //                }
        //            }
        //            return;
        //        }
        //        if (!(Targets[0] is BattleEnemy))
        //        {
        //            return;
        //        }
        //        foreach (CastingSkill item2 in (Targets[0] as BattleEnemy).SkillQueue)
        //        {
        //            item2._CastSpeed += num;
        //        }
        //    }
        //}
    }
}