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
	/// 奥义「超⑨武神霸斩」
	/// 倒计时期间目标无法行动。
	/// 使用时分别在倒计时栏中添加倒计时依次为12345的[超⑨武神霸斩-饼干剑]、[超⑨武神霸斩-饼干剑]、[超⑨武神霸斩-巧克力刀]、[超⑨武神霸斩-巧克力刀]、[超⑨武神霸斩-西瓜剑]。
	/// 该技能只造成9%的伤害。
	/// </summary>
    public class S_Cirno_R_Ex:Skill_Extended
    {
        public override void SkillUseHand(BattleChar Target)
        {
			List<Skill> SkillList = new List<Skill>()
			{
				Skill.TempSkill("S_Cirno_R_Ex_0", this.BChar, this.BChar.MyTeam),
                Skill.TempSkill("S_Cirno_R_Ex_0", this.BChar, this.BChar.MyTeam),
                Skill.TempSkill("S_Cirno_R_Ex_1", this.BChar, this.BChar.MyTeam),
                Skill.TempSkill("S_Cirno_R_Ex_1", this.BChar, this.BChar.MyTeam),
                Skill.TempSkill("S_Cirno_R_Ex_2", this.BChar, this.BChar.MyTeam)
            };
            int num = 1;
            foreach (Skill skill in SkillList)
            {
                skill.Counting = num++;
                BattleSystem.DelayInputAfter(BattleSystem.instance.ForceAction(skill, Target, false, false, false));
            }
        }
    }
}