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
	/// 生死流转斩
	/// 符卡：3——转生剑「圆心流转斩」
	/// 使用后将一张[生死流转斩-派生]加入手卡。
	/// </summary>
    public class S_Youmu_7:SkillExtended_Youmu, IP_SCUpdate
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.MySkill.MySkill.KeyID == "S_Youmu_7")
            {
                Skill skill = Skill.TempSkill("S_Youmu_7_0", this.BChar, null);
                skill.isExcept = true;
                BattleSystem.instance.AllyTeam.Add(skill, true);
            }
        }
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
        //                    if (this.MySkill.MySkill.KeyID == "S_Youmu_7")
        //                    {
        //                        if (this.buffCount_N >= 3)
        //                        {
        //                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                            UnityEngine.Object.Destroy(obj, 1f);
        //                            SkillChange("S_Youmu_Ex_7");
        //                            //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
        //                            break;
        //                        }
        //                    }
        //                    else if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_7")
        //                    {
        //                        if (this.buffCount_N < 3)
        //                        {
        //                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                            UnityEngine.Object.Destroy(obj, 1f);
        //                            SkillChange("S_Youmu_7");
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
                    if (this.MySkill.MySkill.KeyID == "S_Youmu_7" && (MainBuff as B_Youmu_P).Spell_Card >= 3)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_Ex_7");
                        //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                    }
                    else if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_7" && (MainBuff as B_Youmu_P).Spell_Card < 3)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_7");
                        //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                    }
                }
            }
        }
    }
}