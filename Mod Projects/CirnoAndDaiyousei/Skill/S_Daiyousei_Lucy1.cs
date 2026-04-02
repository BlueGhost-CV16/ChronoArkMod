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
    /// 妖符「妖精团团转」
    /// 再起：本回合内没有使用过露西的技能。
    /// </summary>
    public class S_Daiyousei_Lucy1 : SkillExtended_Daiyousei, IP_TurnEndSunked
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
            //Debug.Log("回合结束！");
            if (BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().UsedNum >= 7 && !this.MySkill.BasicSkill && !BattleSystem.instance.AllyTeam.Skills.Contains(this.MySkill))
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
            //this.MySkill.Master.MyTeam.WaitCount += 1;
            this.MySkill.Master.MyTeam.DiscardCount += 1;
            this.MySkill.Master.MyTeam.Draw(1);
        }
    }
}