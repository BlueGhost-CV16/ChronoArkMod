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
using static BattleTeam;
namespace Koakuma
{
    /// <summary>
    /// 「白珍珠的泡沫爱慕」
    /// 展示手中的所有技能，选择其中1个放逐。
    /// </summary>
    public class S_Koakuma_Boss_P_8 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(BattleSystem.instance.AllyTeam.Skills, 
              new SkillButton.SkillClickDel(this.ChoosedSkill_Except), ScriptLocalization.System_SkillSelect.King_1));
        }
        public void ChoosedSkill_Except(SkillButton Mybutton)
        {
            Mybutton.Myskill.Except_Koakuma();
        }
    }
}