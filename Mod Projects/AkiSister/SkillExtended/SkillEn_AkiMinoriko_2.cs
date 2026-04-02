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
namespace AkiSister
{
	/// <summary>
	/// 费用消耗降低1点，使用后向牌库底置入1张「收实者的梨樱草」。
	/// 2费及以上的技能
	/// </summary>
    public class SkillEn_AkiMinoriko_2:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.APChange = -1;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleChar battleChar = null;
            foreach (BattleChar battleChar2 in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (battleChar2.Info.KeyData == "AkiMinoriko")
                {
                    battleChar = battleChar2;
                    break;
                }
            }
            if (battleChar != null)
            {
                EX_AkiMinoriko_P.FlowerAdd_Deck(battleChar, 1);
            }
        }
        public override bool CanSkillEnforce(Skill MainSkill)
        {
            return MainSkill.AP >= 2;
        }
    }
}