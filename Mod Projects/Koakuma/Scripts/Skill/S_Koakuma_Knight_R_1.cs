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
    public class S_Koakuma_Knight_R_1 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            int num = 0;
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (battleChar.Info.KeyData == "Koakuma_GhostBook_Ally" && battleChar.Info.Passive is P_Koakuma_GhostBook p_Koakuma_GhostBook && p_Koakuma_GhostBook.master == this.BChar)
                {
                    num++;
                }
            }
            for (int i = 0; i < this.BChar.Info.LV - num; i++)
            {
                if (this.BChar.NewGhostBook() == null)
                {
                    break;
                }
            }
        }
    }
}