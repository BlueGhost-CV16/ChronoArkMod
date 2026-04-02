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
    /// 原初之希望
    /// 刷新所有调查员的固定能力。
    /// 魔力4 - 额外使所有调查员获得“释放下 1 个固定能力时，回复 1 点费用”。
    /// </summary>
    public class S_Koakuma_Knight_1 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            bool magic = this.BChar.MagicPower_Change(-4);
            foreach (BattleAlly battleAlly in BattleSystem.instance.AllyTeam.AliveChars)
            {
                this.BChar.MyTeam.BasicSkillRefill(battleAlly, battleAlly.BattleBasicskillRefill);
                this.BChar.MyTeam.BasicSkillRefill(battleAlly, battleAlly.BattleBasicskillRefill);
                if (magic)
                {
                    battleAlly.MyBasicSkill.buttonData.ExtendedAdd("SE_Koakuma_Knight_APChange");
                    //battleChar.BuffAdd("B_Koakuma_Knight_1", this.BChar);
                }
            }
        }
    }
}