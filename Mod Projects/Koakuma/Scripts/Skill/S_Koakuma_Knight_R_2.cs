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
namespace Koakuma
{
    /// <summary>
    /// 决心
    /// 获得7点<color=#ED8B9A>魔力X</color>。
    /// <color=#87CEFA>协奏</color>：使所有效果的持续时间延长至7回合。
    /// </summary>
    public class S_Koakuma_Knight_R_2 : Skill_Extended_Koakuma_Knight
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            this.BChar.MagicPower_Change(7);
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                this.BChar.MyTeam.BasicSkillRefill(battleChar, battleChar.BattleBasicskillRefill);
                this.BChar.MyTeam.BasicSkillRefill(battleChar, battleChar.BattleBasicskillRefill);
                if (Koakuma_Knight_Concerto && battleChar != this.BChar)
                {
                    //this.SelfBuff.Clear();
                    battleChar.BuffAdd("B_Koakuma_Knight_0_0", this.BChar);
                    battleChar.BuffAdd("B_Koakuma_Knight_0_1", this.BChar);
                    battleChar.BuffAdd("B_Koakuma_Knight_0_2", this.BChar);
                    battleChar.BuffAdd("B_Koakuma_Knight_0_3", this.BChar);
                    battleChar.BuffAdd("B_Koakuma_Knight_0_4", this.BChar);
                    battleChar.BuffAdd("B_Koakuma_Knight_0_5", this.BChar);
                    battleChar.BuffAdd("B_Koakuma_Knight_0_6", this.BChar);
                    battleChar.BuffAdd("B_Koakuma_Knight_0_7", this.BChar);
                    battleChar.BuffAdd("B_Koakuma_Knight_1", this.BChar);
                }
            }
            base.SkillUseSingle(SkillD, Targets);
        }
        //public override void Koakuma_KnightConcerto()
        //{
        //    base.Koakuma_KnightConcerto();
        //    this.SelfBuff.Clear();
        //    this.BChar.BuffAdd("B_Koakuma_Knight_0_0", this.BChar, RemainTime: 7);
        //    this.BChar.BuffAdd("B_Koakuma_Knight_0_1", this.BChar, RemainTime: 7);
        //    this.BChar.BuffAdd("B_Koakuma_Knight_0_2", this.BChar, RemainTime: 7);
        //    this.BChar.BuffAdd("B_Koakuma_Knight_0_3", this.BChar, RemainTime: 7);
        //    this.BChar.BuffAdd("B_Koakuma_Knight_0_4", this.BChar, RemainTime: 7);
        //    this.BChar.BuffAdd("B_Koakuma_Knight_0_5", this.BChar, RemainTime: 7);
        //    this.BChar.BuffAdd("B_Koakuma_Knight_0_6", this.BChar, RemainTime: 7);
        //    this.BChar.BuffAdd("B_Koakuma_Knight_0_7", this.BChar, RemainTime: 7);
        //}
    }
}