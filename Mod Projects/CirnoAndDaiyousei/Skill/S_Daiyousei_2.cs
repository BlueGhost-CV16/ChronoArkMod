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
	/// 无名「无名之种的萌芽」
	/// 给予所有不拥有“大酱的照料”的友军1层“大酱的照料”。
	/// </summary>
    public class S_Daiyousei_2 : SkillExtended_Daiyousei, IP_TurnEndSunked
    {
        //public override void BattleStartDeck(List<Skill> Skills_Deck)
        //{
        //    if (!BattleSystem.instance.AllyTeam.LucyChar.BuffFind("B_Daiyousei_EX"))
        //    {
        //        //Debug.Log("添加露西隐藏buff");
        //        BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_Daiyousei_EX", BChar);
        //    }
        //    if (BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>() == null)
        //    {
        //        //Debug.Log("新建BV");
        //        BattleSystem.instance.BattleValues.Add(new BV_Daiyousei_EX());
        //    }
        //}
        public void TurnEndSunked()
        {
            bool flag1 = true;
            foreach (BattleChar BattleChar in BattleSystem.instance.AllyList)
            {
                if (BattleChar.BuffFind("B_Daiyousei_0"))
                {
                    flag1 = false;
                }
            }
            //Debug.Log("回合结束！");
            if (flag1 && !this.MySkill.BasicSkill && !BattleSystem.instance.AllyTeam.Skills.Contains(this.MySkill))
            {
                //Debug.Log("发现牌库/弃牌库的此牌！");
                BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().Redraw_EndList.Add(this);
                //BattleSystem.DelayInput(Draw());
            }
        }
        //public IEnumerator Draw()
        //{
        //    yield return null;
        //    foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills_Deck)
        //    {
        //        if (skill == this.MySkill)
        //        {
        //            BattleSystem.instance.AllyTeam.ForceDraw(skill);
        //        }
        //    }
        //    foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills_UsedDeck)
        //    {
        //        if (skill == this.MySkill)
        //        {
        //            BattleSystem.instance.AllyTeam.ForceDraw(skill);
        //        }
        //    }
        //    yield break;
        //}
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            //BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().Redraw_List.Add(this);
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar BattleChar in BattleSystem.instance.AllyList)
            {
                if (!BattleChar.BuffFind("B_Daiyousei_0"))
                {
                    BattleChar.BuffAdd("B_Daiyousei_0", this.BChar);
                }
            }
        }
    }
}