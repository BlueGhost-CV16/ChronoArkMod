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
	/// 狱界剑「二百由旬之一闪」
	/// 随机将一张妖梦的专属技能加入手卡，并使其附带费用消耗-1，放逐，两回合后弃牌。
	/// </summary>
    public class S_Youmu_8:SkillExtended_Youmu, IP_SCUpdate
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (this.MySkill.MySkill.KeyID == "S_Youmu_8")
            {
                List<Skill> list = new List<Skill>();
                List<GDESkillData> list2 = new List<GDESkillData>();
                foreach (GDESkillData item in PlayData.ALLSKILLLIST)
                {
                    if (item.User == "Youmu" && !item.Disposable)
                    {
                        list2.Add(item);
                    }
                }
                //int i = 0;
                //Skill skill = null;
                //for (; i < 100; i++)
                //{
                //    skill = Skill.TempSkill(list2.Random().KeyID, BChar, BChar.MyTeam);
                //    if (!skill.isExcept)
                //    {
                //        break;
                //    }
                //}
                //skill.APChange = -1;
                //skill.isExcept = true;
                //skill.AutoDelete = 2;
                GDESkillData gDESkillData = list2.Random(BChar.GetRandomClass().Main);
                list2.Remove(gDESkillData);
                list.Add(Skill.TempSkill(gDESkillData.Key, BChar, BChar.MyTeam));
                list[0].isExcept = true;
                Skill_Extended skill_Extended = new Skill_Extended();
                list[0].APChange = -1;
                list[0].AutoDelete = 2;
                list[0].ExtendedAdd(skill_Extended);
                BattleSystem.instance.AllyTeam.Add(list[0], NotDraw: true);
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
        //                    if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_8_1")
        //                    {
        //                        if (this.buffCount_N < 3)
        //                        {
        //                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                            UnityEngine.Object.Destroy(obj, 1f);
        //                            SkillChange("S_Youmu_Ex_8_0");
        //                            //Debug.Log("符卡被消耗，" + this.MySkill.MySkill.KeyID);
        //                            break;
        //                        }
        //                        else if (this.buffCount_N < 1)
        //                        {
        //                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                            UnityEngine.Object.Destroy(obj, 1f);
        //                            SkillChange("S_Youmu_8");
        //                            //Debug.Log("符卡被消耗，" + this.MySkill.MySkill.KeyID);
        //                            break;
        //                        }
        //                    }
        //                    if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_8_0")
        //                    {
        //                        if (this.buffCount_N >= 3)
        //                        {
        //                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                            UnityEngine.Object.Destroy(obj, 1f);
        //                            SkillChange("S_Youmu_Ex_8_1");
        //                            //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
        //                            break;
        //                        }
        //                        else if (this.buffCount_N < 1)
        //                        {
        //                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                            UnityEngine.Object.Destroy(obj, 1f);
        //                            SkillChange("S_Youmu_8");
        //                            //Debug.Log("符卡被消耗，" + this.MySkill.MySkill.KeyID);
        //                            break;
        //                        }
        //                    }
        //                    if (this.MySkill.MySkill.KeyID == "S_Youmu_8")
        //                    {
        //                        if (this.buffCount_N >= 1)
        //                        {
        //                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                            UnityEngine.Object.Destroy(obj, 1f);
        //                            SkillChange("S_Youmu_Ex_8_0");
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
                if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_8_1")
                {
                    if ((MainBuff as B_Youmu_P).Spell_Card < 3)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_Ex_8_0");
                        //Debug.Log("符卡被消耗，" + this.MySkill.MySkill.KeyID);
                    }
                    else if ((MainBuff as B_Youmu_P).Spell_Card < 1)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_8");
                        //Debug.Log("符卡被消耗，" + this.MySkill.MySkill.KeyID);
                    }
                }
                if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_8_0")
                {
                    if ((MainBuff as B_Youmu_P).Spell_Card >= 3)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_Ex_8_1");
                        //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                    }
                    else if ((MainBuff as B_Youmu_P).Spell_Card < 1)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_8");
                        //Debug.Log("符卡被消耗，" + this.MySkill.MySkill.KeyID);
                    }
                }
                if (this.MySkill.MySkill.KeyID == "S_Youmu_8" && (MainBuff as B_Youmu_P).Spell_Card >= 1)
                {
                    if (this.MySkill.GetIsSkillinHand)
                    {
                        UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                        UnityEngine.Object.Destroy(obj, 1f);
                    }
                    SkillChange("S_Youmu_Ex_8_0");
                    //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                }
            }
        }
    }
}