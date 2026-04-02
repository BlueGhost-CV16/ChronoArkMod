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
	/// 恶魂
	/// </summary>
    public class S_Youmu_Ex_LucyD_1: S_Youmu_LucyD_1
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_LucyD_1")
            {
                BattleSystem.instance.AllyTeam.Draw(2);
                foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
                {
                    if (battleAlly.Info.KeyData == "Youmu")
                    {
                        BattleSystem.instance.AllyTeam.AP += 2;
                        //EX_ability_Youmu.SpellCardChange(2, battleAlly);
                        BattleSystem.DelayInput(UseSuperCard(battleAlly, 2));
                        battleAlly.BuffAdd("B_Youmu_Ex_LucyD_1", battleAlly);
                    }
                }
            }
        }
    }
}