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
	/// 释放时对全体目标造成1点不会扣除体力极限的伤害，之后由大妖精对所有友军进行1次1点治疗量的治疗。
	/// </summary>
    public class SkillEn_Daiyousei_0:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            bool flag = false;
            foreach (BattleChar BattleChar in BattleSystem.instance.AllyList)
            {
                if (!BattleChar.BuffFind(GDEItemKeys.Buff_B_Neardeath))
                {
                    BattleChar.Damage(this.BChar, 1, false, true);
                }
                if (BattleChar.BuffFind("B_Daiyousei_0"))
                {
                    flag = true;
                }
            }
            if (flag)
            {
                BattleSystem.instance.AllyTeam.AP += 1;
            }
            foreach (BattleChar BattleChar in BattleSystem.instance.EnemyList)
            {
                BattleChar.Damage(this.BChar, 1, false, true);
            }
            foreach (BattleChar BattleChar in BattleSystem.instance.AllyList)
            {
                if (BattleChar.Info.KeyData == "Daiyousei")
                {
                    foreach (BattleChar BattleChar2 in BattleSystem.instance.AllyList)
                    {
                        BattleChar2.Heal(BattleChar, BattleChar.GetStat.reg * 0.1f, BattleChar.GetCri());
                    }
                    break;
                }
            }
            base.SkillUseSingle(SkillD, Targets);
        }
        public override bool CanSkillEnforce(Skill MainSkill)
        {
            return MainSkill.AP >= 1;
        }
    }
}