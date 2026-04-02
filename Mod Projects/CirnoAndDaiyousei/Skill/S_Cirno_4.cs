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
using System.Runtime.InteropServices;

namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 冰符「Sword Freezer」
	/// 探底：如果选择的技能的拥有者为该技能指向的目标，解除其的冻结。
	/// </summary>
    public class S_Cirno_4:Skill_Extended
    {
        public override void BattleStartDeck(List<Skill> Skills_Deck)
        {
            if (!BattleSystem.instance.AllyTeam.LucyChar.BuffFind("B_Daiyousei_EX"))
            {
                //Debug.Log("添加露西隐藏buff");
                BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_Daiyousei_EX", BChar);
            }
            if (BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Daiyousei_EX());
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            Target = Targets[0];
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(CustomMethods.Dredge(this.BChar), new SkillButton.SkillClickDel(this.Del),
              ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DredgeDes"), true));
            //BattleSystem.DelayInput(new WaitForSecondsRealtime(0.1f));
        }
        private void Del(SkillButton Mybutton)
        {
            BattleSystem.instance.AllyTeam.Skills_Deck.Remove(Mybutton.Myskill);
            Skill skill = Mybutton.Myskill.CloneSkill(true, Mybutton.Myskill.Master);
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.BuffFind("B_Cirno_Explorer_R_3_0"))
                {
                    skill._AP = 0;
                }
            }
            BattleSystem.instance.AllyTeam.Skills_Deck.Insert(0, skill);
            if (Mybutton.Myskill.Master == Target)
            {
                BattleSystem.DelayInputAfter(this.BuffRemove(Target));
            }
            new WaitForSecondsRealtime(0.1f);
        }
        private IEnumerator BuffRemove(BattleChar Target)
        {
            yield return null;
            Target.BuffRemove("B_Cirno_T_1");
            yield break;
        }
        private BattleChar Target = null;
    }
}