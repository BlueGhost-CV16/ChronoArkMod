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
	/// 「金色传说」
	/// 手中每个带有「红叶标记」的技能都会增加该技能20%的治疗量。
	/// 使用后，为手中所有技能添加<sprite name="AkiSister_B_AkiSizuha_P_S"><color=#FF3030>「红叶标记」</color>。
	/// </summary>
    public class S_AkiSizuha_Boss_6:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            if (BattleSystem.instance != null )
            {
                int num = 0;
                List<Skill> list = new List<Skill>();
                list.AddRange(BattleSystem.instance.AllyTeam.Skills);
                foreach (Skill skill in list)
                {
                    if (EX_AkiSizuha_P.LeafCheck(skill))
                    {
                        num++;
                    }
                }
                this.PlusSkillPerFinal.Heal = 20 * num;
            }
        }
        public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingleAfter(SkillD, Targets);
            BattleSystem.DelayInputAfter(this.Del());
        }
        public IEnumerator Del()
        {
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
            {
                if (skill != this.MySkill)
                {
                    EX_AkiSizuha_P.LeafAdd(skill);
                    yield return new WaitForSecondsRealtime(0.1f);
                }
            }
            yield return null;
        }
    }
}