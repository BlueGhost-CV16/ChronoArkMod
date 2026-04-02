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
	/// 「待宵反射卫星斩」
	/// </summary>
    public class S_Youmu_Ex_10: S_Youmu_10_Base//, IP_TurnEnd, IP_PlayerTurn
    {
        public override string DescExtended(string desc)
        {
            if (BattleSystem.instance != null)
            {
                return base.DescExtended(desc)?.Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, new GDESkillData("S_Youmu_Ex_10_0").Effect_Target.DMG_Per)).ToString());
            }
            return base.DescExtended(desc)?.Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, 100f)).ToString());
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            //EX_ability_Youmu.SpellCardChange(2, this.BChar);
            BattleSystem.DelayInput(UseSuperCard(this.BChar, 2));
            base.SkillUseSingle(SkillD, Targets);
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
        //            if (SkillD.MySkill.KeyID == "S_Youmu_Ex_10")
        //            {
        //                buff_count += 1;
        //            }
        //        }
        //        for (int i = 0; i < buff_count; i++)
        //        {
        //            if (!this.BChar.BuffFind("B_Youmu_Ex_10"))
        //            {
        //                this.BChar.BuffAdd("B_Youmu_Ex_10", this.BChar);
        //            }
        //            else if (this.BChar.BuffFind("B_Youmu_Ex_10") && this.BChar.BuffReturn("B_Youmu_Ex_10").StackNum != buff_count)
        //            {
        //                this.BChar.BuffAdd("B_Youmu_Ex_10", this.BChar);
        //            }
        //        }
        //    }
        //}
        //bool turnEnd = false;
        //public void Turn()
        //{
        //    turnEnd = false;
        //}
        //public void TurnEnd()
        //{
        //    if (this.BChar.BuffReturn("B_Youmu_P").StackNum > 2 && !turnEnd)
        //    {
        //        EX_ability_Youmu.SpellCardChange(1, this.BChar);
        //        this.MySkill.AutoDelete += 1;
        //        turnEnd = true;
        //    }
        //}
        //public override bool Terms()
        //{
        //    return false;
        //}
    }
}