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
	/// 实符「谷物神的无动于衷」
	/// 丢弃手中这个技能以外所有带有<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>的技能，并将等于丢弃技能数量的<color=#D1EEEE>「悲秋·收实者的梨樱草」</color>置入手中。
	/// </summary>
    public class S_AkiMinoriko_Boss_5 : Skill_Extended_Aki
    {
        public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingleAfter(SkillD, Targets);
            BattleSystem.DelayInputAfter(this.Del());
        }
        public IEnumerator Del()
        {
            yield return new WaitForFixedUpdate();
            int num = 0;
            List<Skill> list = new List<Skill>();
            list.AddRange(BattleSystem.instance.AllyTeam.Skills);
            foreach (Skill skill in list)
            {
                if (EX_AkiMinoriko_P.PotatoCheck(skill))
                {
                    num++;
                    skill.Delete(false);
                    yield return new WaitForSecondsRealtime(0.1f);
                }
            }
            yield return new WaitForFixedUpdate();
            EX_AkiMinoriko_P.FlowerAdd(this.BChar, num, true);
            yield return null;
        }
    }
}