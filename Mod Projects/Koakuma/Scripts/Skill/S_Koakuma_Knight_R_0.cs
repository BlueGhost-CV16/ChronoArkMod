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
    public class S_Koakuma_Knight_R_0 : Skill_Extended, IP_SkillUse_BasicSkill
    {
        int num = 1;
        public override IEnumerator DrawAction()
        {
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                this.BChar.MyTeam.BasicSkillRefill(battleChar, battleChar.BattleBasicskillRefill);
                this.BChar.MyTeam.BasicSkillRefill(battleChar, battleChar.BattleBasicskillRefill);
            }
            return base.DrawAction();
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", num.ToString());
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            for (int i = 1; i <= num; i++)
            {
                if (this.BChar.MagicPower_Change(-1))
                {
                    Skill skill1 = Skill.TempSkill("S_Koakuma_Knight_P_Sword_1", this.BChar, this.BChar.MyTeam);
                    skill1.Counting = i;
                    BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(this.BChar, skill1, UseButton: false));
                }
                else
                {
                    break;
                }
            }
        }
        public void SkillUseBasicSkill(Skill skill)
        {
            num++;
        }
    }
}