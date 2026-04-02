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
	/// 结跏跗斩
	/// 符卡：2——奥义「西行春风斩」
	/// 同时攻击一个随机目标，如果只攻击一个目标，本次攻击必定暴击。
	/// </summary>
    public class S_Youmu_3: SkillExtended_Youmu, IP_SCUpdate
    {
        public override void Init()
        {
            base.Init();
            SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
            //if (this.BChar.BuffFind("B_Youmu_P"))
            //{
            //    this.SCUpdate(this.BChar, this.BChar.BuffReturn("B_Youmu_P"));
            //}
        }
        //public int buffCount_L = 0;
        //public int buffCount_N = 0;
        public int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.Fixed_count += 1;
            if (this.Fixed_count >= 12)
            {
                this.Fixed_count = 0;
                //if (this.BChar.BuffFind("B_Youmu_P"))
                //{
                //    this.buffCount_N = this.BChar.BuffReturn("B_Youmu_P").StackNum;
                //}
                //else
                //{
                //    this.buffCount_N = 0;
                //}
                //if (buffCount_N != buffCount_L && !this.MySkill.BasicSkill && !this.MySkill.isExcept && BattleSystem.instance != null && !this.MySkill.IsNowCounting)
                //{
                //    //Debug.Log("符卡层数:" + this.buffCount_N);
                //    foreach (string card in YoumuCard)
                //    {
                //        if (this.MySkill.MySkill.KeyID == card)
                //        {
                //            if (this.MySkill.MySkill.KeyID == "S_Youmu_3")
                //            {
                //                if (this.buffCount_N >= 2)
                //                {
                //                    UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                //                    UnityEngine.Object.Destroy(obj, 1f);
                //                    SkillChange("S_Youmu_Ex_3");
                //                    //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                //                    break;
                //                }
                //            }
                //            else if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_3")
                //            {
                //                if (this.buffCount_N < 2)
                //                {
                //                    UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                //                    UnityEngine.Object.Destroy(obj, 1f);
                //                    SkillChange("S_Youmu_3");
                //                    //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                //                    break;
                //                }
                //            }
                //            break;
                //        }
                //    }
                //}
                //if (this.BChar.BuffFind("B_Youmu_P"))
                //{
                //    this.buffCount_L = this.BChar.BuffReturn("B_Youmu_P").StackNum;
                //}
                //else
                //{
                //    this.buffCount_L = 0;
                //}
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
                //Debug.Log("当前符卡为" + this.oldSkill);
            }
        }
        public void SCUpdate(BattleChar BuffMaster, Buff MainBuff)
        {
            if (!this.MySkill.BasicSkill && !this.MySkill.isExcept && BattleSystem.instance != null && !this.MySkill.IsNowCounting)
            {
                //Debug.Log("符卡层数:" + this.buffCount_N);
                if (YoumuCard.Contains<string>(this.MySkill.MySkill.KeyID))
                {
                    if (this.MySkill.MySkill.KeyID == "S_Youmu_3" && (MainBuff as B_Youmu_P).Spell_Card >= 2)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_Ex_3");
                        //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                    }
                    else if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_3" && (MainBuff as B_Youmu_P).Spell_Card < 2)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_3");
                        //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                    }
                }
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (this.MySkill.MySkill.KeyID == "S_Youmu_3")
            {
                base.SkillUseSingle(SkillD, Targets);   
                List<BattleChar> list = new List<BattleChar>();
                list.AddRange(BattleSystem.instance.EnemyTeam.AliveChars);
                list.Remove(Targets[0]);
                if (list.Count >= 1)
                {
                    Targets.Add(list.Random(BChar.GetRandomClass().Main));
                }
                if (Targets.Count == 1)
                {
                    On();
                }
                else
                {
                    Off();
                }
            }
        }
        public void On()
        {
            PlusSkillStat.cri = 100f;
            this.NotCount = true;
        }
        public void Off()
        {
            PlusSkillStat.cri = 0;
            this.NotCount = false;
        }
    }
}