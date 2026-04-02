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
	/// 冻青蛙！
	/// 本回合内，每产生一次冻结，回复1点费用并抽取1个技能。
	/// </summary>
    public class S_Cirno_Lucy3:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.Chars)
            {
                if (battleChar.Info.KeyData == "Cirno")
                {
                    BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(CustomMethods.Dredge(battleChar), new SkillButton.SkillClickDel(CustomMethods.Dredge_Del),
                      ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DredgeDes"), true));
                }
            }
            BattleSystem.DelayInputAfter(this.Draw());
            //BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_Cirno_Lucy3", BChar);
        }
        private IEnumerator Draw()
        {
            yield return null;
            this.MySkill.Master.MyTeam.Draw(2);
            yield break;
        }
    }
}