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
namespace Komachi
{
	/// <summary>
	/// 魂符「魂之游戏」
	/// 抽取2个技能。
	/// 如果小町存活，往手中置入1张随机怨灵技能。
	/// </summary>
    public class S_Komachi_Lucy_0 : Skill_Extended_Komachi
    {
        public override void Init()
        {
            base.Init();
            base.Distance_Left = 0;
            base.Distance_Right = 10;
            base.Distance_Named = false;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.instance.AllyTeam.Draw(1);
            if (MainP.Distance_Check(0, 2))
            {
                BattleSystem.DelayInputAfter(this.Del1());
            }
            if (MainP.Distance_Check(3, 6))
            {
                BattleSystem.DelayInputAfter(this.Del2());
            }
            if (MainP.Distance_Check(7, 10))
            {
                BattleSystem.DelayInputAfter(this.Del3());
            }
        }
        IEnumerator Del1()
        {
            BattleSystem.instance.AllyTeam.Draw(1);
            foreach (BattleChar b in BattleSystem.instance.AllyList)
            {
                if (b.Info.KeyData == "Komachi" && !b.IsDead)
                {
                    BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Komachi_P_" + RandomManager.RandomInt(b.GetRandomClass().Main, 0, 3).ToString(), b, b.MyTeam), true);
                    BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Komachi_P_" + RandomManager.RandomInt(b.GetRandomClass().Main, 0, 3).ToString(), b, b.MyTeam), true);
                    break;
                }
            }
            yield return null;
        }
        IEnumerator Del2()
        {
            BattleSystem.instance.AllyTeam.Draw(1);
            BattleSystem.instance.AllyTeam.AP++;
            yield return null;
        }
        IEnumerator Del3()
        {
            BattleSystem.instance.AllyTeam.AP += 3;
            yield return null;
        }
    }
}