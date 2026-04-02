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
using Spine;
namespace Youmu
{
    /// <summary>
    /// 反射下界斩
    /// 无法使用。
    /// 该技能位于手中时，敌人每次行动后，如果造成了伤害，对其进行一次&a（50%攻击力）点伤害的反击。
    /// </summary>
    public class S_Youmu_10 : S_Youmu_10_Base
    {
        public override string DescExtended(string desc)
        {
            if (BattleSystem.instance != null)
            {
                return base.DescExtended(desc)?.Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, new GDESkillData("S_Youmu_10_0").Effect_Target.DMG_Per)).ToString());
            }
            return base.DescExtended(desc)?.Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, 50f)).ToString());
        }
        //public new int Fixed_count = 1;
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    this.Fixed_count += 1;
        //    if (this.Fixed_count >= 12 && BattleSystem.instance != null)
        //    {
        //        this.Fixed_count = 0;
        //        int buff_count = 0;
        //        foreach (Skill SkillD in BattleSystem.instance.AllyTeam.Skills)
        //        {
        //            if (SkillD.MySkill.KeyID == "S_Youmu_10")
        //            {
        //                buff_count += 1;
        //            }
        //        }
        //        for (int i = 0; i < buff_count; i++)
        //        {
        //            if(!this.BChar.BuffFind("B_Youmu_10"))
        //            {
        //                this.BChar.BuffAdd("B_Youmu_10", this.BChar);
        //            }
        //            else if (this.BChar.BuffFind("B_Youmu_10") && this.BChar.BuffReturn("B_Youmu_10").StackNum != buff_count)
        //            {
        //                this.BChar.BuffAdd("B_Youmu_10", this.BChar);
        //            }
        //        }
        //    }
        //}
        //public override bool Terms()
        //{
        //    return false;
        //}
    }
}