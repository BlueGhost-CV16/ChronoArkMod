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
    public class SE_Youmu_9 : Skill_Extended, IP_SCUsed
    {
        //public int buffCount_L = 0;
        //public int buffCount_N = 0;
        //public void SCUpdate(BattleChar BuffMaster, Buff MainBuff)
        //{
        //    if (this.MySkill.GetIsSkillinHand)
        //    {
        //        if (this.BChar.BuffFind("B_Youmu_P"))
        //        {
        //            this.buffCount_N = this.BChar.BuffReturn("B_Youmu_P").StackNum;
        //        }
        //        else
        //        {
        //            this.buffCount_N = 0;
        //        }
        //        if (buffCount_N != buffCount_L && BattleSystem.instance != null && !this.MySkill.IsNowCounting)
        //        {
        //            if (buffCount_L > buffCount_N)
        //            {
        //                this.APChange -= buffCount_L - buffCount_N;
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
        //    }
        //}
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            this.APChange = 0;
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