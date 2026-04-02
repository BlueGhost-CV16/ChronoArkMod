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
	/// 魂魄「幽明求闻持聪明之法」
	/// </summary>
    public class S_Youmu_Ex_R_1: S_Youmu_R_1
    {
        public override bool Terms()
        {
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_R_1" && BattleSystem.instance != null)
            {
                return EX_ability_Youmu.CheckCard(5, this.BChar);
            }
            return true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            //EX_ability_Youmu.SpellCardChange(5, this.BChar);
            BattleSystem.DelayInput(UseSuperCard(this.BChar, 5));
            MasterAudio.PlaySound("S_Youmu_R_1");
        }
    }
}