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
	/// 人符「现世斩」
	/// 命中后，如果敌人仍有行动，强制使敌人陷入保护结界。
	/// </summary>
    public class S_Youmu_R_3:SkillExtended_Youmu, IP_SCUpdate
    {
        public override void Init()
        {
            base.Init();
            //if (this.BChar.BuffFind("B_Youmu_P"))
            //{
            //    this.SCUpdate(this.BChar, this.BChar.BuffReturn("B_Youmu_P"));
            //}
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            MySkill.MySkill.Effect_Target.Buffs.Clear();
            this.TargetBuff.Clear();
            base.SkillUseSingle(SkillD, Targets);
        }
        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            if (BattleSystem.instance != null && this.MySkill.MySkill.KeyID == "S_Youmu_R_3")
            {
                foreach (CastingSkill item in BattleSystem.instance.EnemyCastSkills)
                {
                    if (item.skill.Master == hit)
                    {
                        if (hit is BattleEnemy && (hit as BattleEnemy).Boss)
                        {
                            hit.BuffAdd("B_Youmu_Limit_Boss", this.BChar, false, 0, false, -1, false);
                        }
                        else
                        {
                            hit.BuffAdd("B_Youmu_Limit", this.BChar, false, 0, false, -1, false);
                        }
                        break;
                    }
                }
            }
            //EX_ability_Youmu.SpellCardChange(1,this.BChar);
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
        //                    if (this.MySkill.MySkill.KeyID == "S_Youmu_R_3")
        //                    {
        //                        if (this.buffCount_N >= 5)
        //                        {
        //                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                            UnityEngine.Object.Destroy(obj, 1f);
        //                            SkillChange("S_Youmu_Ex_R_3");
        //                            //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
        //                            break;
        //                        }
        //                    }
        //                    else if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_R_3")
        //                    {
        //                        if (this.buffCount_N < 5)
        //                        {
        //                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                            UnityEngine.Object.Destroy(obj, 1f);
        //                            SkillChange("S_Youmu_R_3");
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
        //public static void SpecialCGRemove(SkillParticle particle)
        //{
        //    particle.SpacialCGMainCharacter.ForEach(g => GameObject.Destroy(g));
        //    particle.IsSpacialCG = false;
        //    particle.IsUsingMainCam = false;
        //    if (!particle.ForceDelayWaitTimealsoNoCG) particle.ForceDelayWaitTime = 0f;
        //    if (particle.SpacialCGCam != null)
        //    {
        //        UnityEngine.Object.Destroy(particle.SpacialCGCam);
        //        Camera[] componentsInChildren = particle.SpacialCGCam.GetComponentsInChildren<Camera>();
        //        for (int j = 0; j < componentsInChildren.Length; j++)
        //        {
        //            componentsInChildren[j].enabled = false;
        //        }
        //    }
        //}
        //public GameObject ParticleChangeDelegate(GameObject particle)
        //{
        //    particle.SetActive(false);
        //    SpecialCGRemove(particle.GetComponent<SkillParticle>());
        //    return particle;
        //}
        public void SCUpdate(BattleChar BuffMaster, Buff MainBuff)
        {
            if (!this.MySkill.BasicSkill && !this.MySkill.isExcept && BattleSystem.instance != null && !this.MySkill.IsNowCounting)
            {
                //Debug.Log("符卡层数:" + this.buffCount_N);
                if (YoumuCard.Contains<string>(this.MySkill.MySkill.KeyID))
                {
                    if (this.MySkill.MySkill.KeyID == "S_Youmu_R_3" && (MainBuff as B_Youmu_P).Spell_Card >= 5)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_Ex_R_3");
                        //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                    }
                    else if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_R_3" && (MainBuff as B_Youmu_P).Spell_Card < 5)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_R_3");
                        //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                    }
                }
            }
        }
    }
}