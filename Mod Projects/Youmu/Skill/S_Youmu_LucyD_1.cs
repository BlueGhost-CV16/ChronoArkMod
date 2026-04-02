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
	/// 伊吹瓢
	/// 符卡：2——奇妙半身
	/// 抽2张牌，使妖梦获得1层符卡层数。
	/// </summary>
    public class S_Youmu_LucyD_1:SkillExtended_Youmu, IP_SCUpdate
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.MySkill.MySkill.KeyID == "S_Youmu_LucyD_1")
            {
                BattleSystem.instance.AllyTeam.Draw(2);
                foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
                {
                    if (battleAlly.Info.KeyData == "Youmu")
                    {
                        EX_ability_Youmu.SpellCardChange(1, battleAlly);
                        break;
                    }
                }
            }
        }
        public override void Init()
        {
            base.Init();
            //foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
            //{
            //    if (battleAlly.Info.KeyData == "Youmu")
            //    {
            //        if (battleAlly.BuffFind("B_Youmu_P"))
            //        {
            //            this.SCUpdate(battleAlly, battleAlly.BuffReturn("B_Youmu_P"));
            //        }
            //        break;
            //    }
            //}
        }
        //public int buffCount = 0;
        //public int Fixed_count = 0;
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    this.Fixed_count += 1;
        //    if (this.Fixed_count >= 12 && BattleSystem.instance != null)
        //    {
        //        this.Fixed_count = 0;
        //        foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
        //        {
        //            if (battleAlly.Info.KeyData == "Youmu")
        //            {
        //                if (battleAlly.BuffFind("B_Youmu_P") && buffCount != battleAlly.BuffReturn("B_Youmu_P").StackNum && !this.MySkill.BasicSkill && !this.MySkill.isExcept)
        //                {
        //                    this.buffCount = battleAlly.BuffReturn("B_Youmu_P").StackNum;
        //                    //Debug.Log("符卡层数:" + this.buffCount);
        //                    foreach (string card in YoumuCard)
        //                    {
        //                        if (this.MySkill.MySkill.KeyID == card)
        //                        {
        //                            if (this.MySkill.MySkill.KeyID == "S_Youmu_LucyD_1")
        //                            {
        //                                if (battleAlly.BuffReturn("B_Youmu_P").StackNum >= 2)
        //                                {
        //                                    UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                                    UnityEngine.Object.Destroy(obj, 1f);
        //                                    SkillChange("S_Youmu_Ex_LucyD_1");
        //                                    //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
        //                                    break;
        //                                }
        //                            }
        //                            else if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_LucyD_1")
        //                            {
        //                                if (battleAlly.BuffReturn("B_Youmu_P").StackNum < 2)
        //                                {
        //                                    UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                                    UnityEngine.Object.Destroy(obj, 1f);
        //                                    SkillChange("S_Youmu_LucyD_1");
        //                                    //Debug.Log("符卡被消耗" + this.MySkill.MySkill.KeyID);
        //                                    break;
        //                                }
        //                            }
        //                        }
        //                    }
        //                }
        //            }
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
                    if (this.MySkill.MySkill.KeyID == "S_Youmu_LucyD_1" && (MainBuff as B_Youmu_P).Spell_Card >= 2)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_Ex_LucyD_1");
                        //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                    }
                    else if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_LucyD_1" && (MainBuff as B_Youmu_P).Spell_Card < 2)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_LucyD_1");
                        //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                    }
                }
            }
        }
    }
}