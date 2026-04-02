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
	/// 秋符「秋实的丰穰」
	/// 随机为2个手中的技能添加「番薯标记」。
	/// </summary>
    public class S_AkiMinoriko_2 : Skill_Extended_Aki
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            List<Skill> list = new List<Skill>();
            for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
            {
                if (!EX_AkiMinoriko_P.PotatoCheck(BattleSystem.instance.AllyTeam.Skills[i]))
                {
                    list.Add(BattleSystem.instance.AllyTeam.Skills[i]);
                }
            }
            if (list.Count > 1)
            {
                Skill skill1 = list.Random(this.BChar.GetRandomClass().Main);
                list.Remove(skill1);
                Skill skill2 = list.Random(this.BChar.GetRandomClass().Main);
                EX_AkiMinoriko_P.PotatoAdd(skill1);
                EX_AkiMinoriko_P.PotatoAdd(skill2);
                //skill1.ExtendedAdd("SE_AkiMinoriko_P");
                //skill2.ExtendedAdd("SE_AkiMinoriko_P");
            }
            else if (list.Count > 0)
            {
                EX_AkiMinoriko_P.PotatoAdd(list[0]);
            }
        }
    }
}