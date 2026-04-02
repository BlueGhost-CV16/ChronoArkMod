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
	/// 秋符「秋风的骑袭」
	/// 重复释放手牌中的<color=#D1EEEE>「牧凋人的杏棠花」</color>的数量的次数。
	/// </summary>
    public class S_AkiSizuha_Boss_3 : Skill_Extended_Aki
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            int num = 0;
            for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
            {
                if (BattleSystem.instance.AllyTeam.Skills[i].MySkill.KeyID == "S_AkiSizuha_Boss_P")
                {
                    num++;
                }
            }
            for (int i = 0; i < num; i++)
            {
                BattleSystem.DelayInput(Plushit(Targets));
            }
        }
        public IEnumerator Plushit(List<BattleChar> Targets)
        {
            yield return new WaitForSecondsRealtime(0.1f);
            if (Targets[0].MyTeam.AliveChars.Count != 0)
            {
                this.BChar.ParticleOut(MySkill, MySkill, Targets[0].MyTeam.AliveChars.Random(this.BChar.GetRandomClass().Main));
            }
        }
    }
}