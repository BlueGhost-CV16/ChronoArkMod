using GameDataEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Youmu
{
    public class S_Youmu_10_Base : SkillExtended_Youmu, IP_SCUpdate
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
        //                    if (this.MySkill.MySkill.KeyID == "S_Youmu_10")
        //                    {
        //                        if (this.buffCount_N >= 2)
        //                        {
        //                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                            UnityEngine.Object.Destroy(obj, 1f);
        //                            SkillChange("S_Youmu_Ex_10");
        //                            //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
        //                            break;
        //                        }
        //                    }
        //                    else if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_10")
        //                    {
        //                        if (this.buffCount_N < 2)
        //                        {
        //                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
        //                            UnityEngine.Object.Destroy(obj, 1f);
        //                            SkillChange("S_Youmu_10");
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
                    if (this.MySkill.MySkill.KeyID == "S_Youmu_10" && (MainBuff as B_Youmu_P).Spell_Card >= 2)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_Ex_10");
                        //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                    }
                    else if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_10" && (MainBuff as B_Youmu_P).Spell_Card < 2)
                    {
                        if (this.MySkill.GetIsSkillinHand)
                        {
                            UnityEngine.Object obj = UnityEngine.Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkillEffect"), MySkill.MyButton.transform);
                            UnityEngine.Object.Destroy(obj, 1f);
                        }
                        SkillChange("S_Youmu_10");
                        //Debug.Log("符卡层数达到，" + this.MySkill.MySkill.KeyID);
                    }
                }
            }
        }
    }
}
