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
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 使用时给予自身一层“大酱的照料”。
	/// </summary>
    public class SkillEn_Daiyousei_1:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            foreach (BattleChar BattleChar in BattleSystem.instance.AllyList)
            {
                if (BattleChar.Info.KeyData == "Daiyousei")
                {
                    foreach (BattleChar BattleChar1 in BattleSystem.instance.AllyList)
                    {
                        if (!BattleChar1.BuffFind("B_Daiyousei_0"))
                        {
                            BattleChar1.BuffAdd("B_Daiyousei_0", BattleChar);
                        }
                    }
                }
            }
            base.SkillUseSingle(SkillD, Targets);
        }
    }
}