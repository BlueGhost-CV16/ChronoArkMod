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
	/// 妖梦每消耗1层符卡层数，费用消耗降低1点。
	/// 2费及以下的技能
	/// </summary>
    public class SkillEn_Youmu_1:Skill_Extended, IP_SCUsed//, IP_SCUpdate
    {   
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
        //        foreach (BattleChar BattleChar in BattleSystem.instance.AllyTeam.AliveChars)
        //        {
        //            if(BattleChar.Info.KeyData == "Youmu")
        //            {
        //                if (this.MySkill.GetIsSkillinHand)
        //                {
        //                    if (this.BChar.BuffFind("B_Youmu_P"))
        //                    {
        //                        this.buffCount_N = this.BChar.BuffReturn("B_Youmu_P").StackNum;
        //                    }
        //                    else
        //                    {
        //                        this.buffCount_N = 0;
        //                    }
        //                    if (buffCount_N != buffCount_L && BattleSystem.instance != null && !this.MySkill.IsNowCounting)
        //                    {
        //                        if (buffCount_L > buffCount_N)
        //                        {
        //                            this.APChange -= buffCount_L - buffCount_N;
        //                        }
        //                    }
        //                    if (this.BChar.BuffFind("B_Youmu_P"))
        //                    {
        //                        this.buffCount_L = this.BChar.BuffReturn("B_Youmu_P").StackNum;
        //                    }
        //                    else
        //                    {
        //                        this.buffCount_L = 0;
        //                    }
        //                }
        //            }
        //        }
        //        //Debug.Log("当前符卡为" + this.oldSkill);
        //    }
        //}
        //public void SCUpdate(BattleChar BuffMaster, Buff MainBuff)
        //{
        //    if (BattleSystem.instance != null && this.MySkill.GetIsSkillinHand)
        //    {
        //        foreach (BattleChar BattleChar in BattleSystem.instance.AllyTeam.AliveChars)
        //        {
        //            if (BattleChar.Info.KeyData == "Youmu")
        //            {
        //                if (BattleChar.BuffFind("B_Youmu_P"))
        //                {
        //                    this.buffCount_N = BattleChar.BuffReturn("B_Youmu_P").StackNum;
        //                }
        //                else
        //                {
        //                    this.buffCount_N = 0;
        //                }
        //                if (buffCount_N != buffCount_L && BattleSystem.instance != null && !this.MySkill.IsNowCounting)
        //                {
        //                    if (buffCount_L > buffCount_N)
        //                    {
        //                        this.APChange -= buffCount_L - buffCount_N;
        //                    }
        //                }
        //                if (BattleChar.BuffFind("B_Youmu_P"))
        //                {
        //                    this.buffCount_L = BattleChar.BuffReturn("B_Youmu_P").StackNum;
        //                }
        //                else
        //                {
        //                    this.buffCount_L = 0;
        //                }
        //            }
        //        }
        //
        //    }
        //}
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            this.APChange = 0;
            foreach (BattleChar BattleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (BattleChar.Info.KeyData == "Youmu")
                {
                    BattleChar.MyTeam.BasicSkillRefill(BattleChar, BattleChar.BattleBasicskillRefill);
                    BattleChar.MyTeam.BasicSkillRefill(BattleChar, BattleChar.BattleBasicskillRefill);
                }
            }
        }
        public override void Init()
        {
            base.Init();
            this.APChange = 0;
        }
        public void SCUsed(BattleChar BuffMaster, Buff MainBuff)
        {
            if (BattleSystem.instance != null && !this.MySkill.IsNowCounting && this.MySkill.GetIsSkillinHand)
            {
                this.APChange--;
            }
        }
    }
}