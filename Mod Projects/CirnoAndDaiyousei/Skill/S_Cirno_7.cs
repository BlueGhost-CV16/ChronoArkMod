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
	/// 冰符「Icicle Machine Gun」
	/// 如果指向的目标拥有的冻伤层数不大于1层，将一张1费迅速，附带放逐与1回合后弃牌的冰符「Icicle Machine Gun」置入手牌。
	/// </summary>
    public class S_Cirno_7:Skill_Extended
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
        public override void Init()
        {
            base.Init();
            PlusSkillStat.Penetration = 100f;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            //if (!Targets[0].BuffFind("B_Cirno_0") || Targets[0].BuffReturn("B_Cirno_0").StackNum <= 1)
            //{
                Skill skill = Skill.TempSkill("S_Cirno_7", BChar, BChar.MyTeam);
                skill.isExcept = true;
                skill.AP = 1;
                skill.NotCount = true;
                skill.AutoDelete = 1;
                BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
            //}
            //else
            if (Targets[0].BuffFind("B_Cirno_0"))
            {
                if (Targets[0].BuffReturn("B_Cirno_0").StackNum >= 3)
                {
                    BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(CustomMethods.Dredge(this.BChar), new SkillButton.SkillClickDel(CustomMethods.Dredge_Del),
                      ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DredgeDes"), true));
                }
            }
        }
    }
}