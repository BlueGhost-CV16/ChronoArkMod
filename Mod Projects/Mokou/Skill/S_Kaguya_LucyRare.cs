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
namespace Mokou
{
	/// <summary>
	/// 「永夜归返」
	/// 记录下当前法力值、全队的HP、体力极限、增益状态、减益状态。将一张2费的使用后放逐的「永夜归返　-世间开明-」加入手卡。
	/// </summary>
    public class S_Kaguya_LucyRare:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (BattleSystem.instance != null && BattleSystem.instance.GetBattleValue<BV_Kaguya_LucyRare_Record>() == null)
            {
                BattleSystem.instance.BattleValues.Add(new BV_Kaguya_LucyRare_Record());
                BattleSystem.instance.GetBattleValue<BV_Kaguya_LucyRare_Record>().BV_Kaguya_LucyRare_Recorded();
                Skill skill = Skill.TempSkill("S_Kaguya_LucyRare_0", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
                BattleSystem.instance.AllyTeam.Add(skill, true);
            }
            else if (BattleSystem.instance != null)
            {
                BattleSystem.instance.GetBattleValue<BV_Kaguya_LucyRare_Record>().BV_Kaguya_LucyRare_Recorded();
                Skill skill = Skill.TempSkill("S_Kaguya_LucyRare_0", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
                BattleSystem.instance.AllyTeam.Add(skill, true);
            }
        }
    }
}