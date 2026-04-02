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
	/// 冻符「Minus K」
	/// 如果指向的目标已经处于冻结，解除冻结并施加“过冷”。
	/// </summary>
    public class S_Cirno_8:Skill_Extended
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
            MasterAudio.PlaySound("S_Cirno_8");
            base.SkillUseSingle(SkillD, Targets);
            //MySkill.MySkill.Effect_Target.Buffs.Clear();
            this.TargetBuff.Clear();
            foreach (BattleChar b in Targets)
            {
                if (b.BuffFind("B_Cirno_T_1"))
                {
                    b.BuffReturn("B_Cirno_T_1").SelfDestroy();
                    b.BuffAdd("B_Cirno_T_8", this.BChar);
                }
                else
                {
                    b.BuffAdd("B_Cirno_0", this.BChar);
                    b.BuffAdd("B_Cirno_0", this.BChar);
                }
            }
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(CustomMethods.Dredge(this.BChar), new SkillButton.SkillClickDel(CustomMethods.Dredge_Del),
              ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DredgeDes"), true));
        }
    }
}