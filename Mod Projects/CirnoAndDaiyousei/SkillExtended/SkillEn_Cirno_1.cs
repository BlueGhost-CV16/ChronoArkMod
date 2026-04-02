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
	/// 该技能可在无法行动状态下使用。使用时给予目标冻结。
	/// 1费及以下的治疗技能
	/// </summary>
    public class SkillEn_Cirno_1:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.CanUseStun = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            //foreach (BattleChar BattleChar in Targets)
            //{
            //    BattleChar.BuffAdd("B_Cirno_T_1", this.BChar);
            //}
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(CustomMethods.Dredge(this.BChar), new SkillButton.SkillClickDel(CustomMethods.Dredge_Del),
              ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DredgeDes"), true));
            base.SkillUseSingle(SkillD, Targets);
        }
        //public override bool CanSkillEnforce(Skill MainSkill)
        //{
        //    return MainSkill.IsHeal && MainSkill.AP <= 1;
        //}
    }
}