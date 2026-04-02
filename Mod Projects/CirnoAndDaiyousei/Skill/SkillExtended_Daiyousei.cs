using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CirnoAndDaiyousei
{
    public class SkillExtended_Daiyousei : Skill_Extended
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
        //public void TurnEnd()
        //{
        //    //Debug.Log("回合结束！");
        //    if (BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().HealedNum >= 3 && !this.MySkill.BasicSkill && !BattleSystem.instance.AllyTeam.Skills.Contains(this.MySkill))
        //    {
        //        //Debug.Log("发现牌库/弃牌库的此牌！");
        //        BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().Redraw_EndList.Add(this);
        //        //BattleSystem.DelayInput(Draw());
        //    }
        //}
        public void Redraw_EndDraw()
        {
            BattleSystem.DelayInput(Draw());
        }
        public void Redraw_EndDraw1()
        {
            BattleSystem.DelayInput(Draw1());
        }
        public IEnumerator Draw()
        {
            yield return null;
            //foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills_Deck)
            //{
            //    if (skill == this.MySkill)
            //    {
            //        BattleSystem.instance.AllyTeam.ForceDraw(skill);
            //    }
            //}
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills_UsedDeck)
            {
                if (skill == this.MySkill)
                {
                    BattleSystem.instance.AllyTeam.ForceDraw(skill);
                }
            }
            yield break;
        }
        public IEnumerator Draw1()
        {
            yield return null;
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills_Deck)
            {
                if (skill == this.MySkill)
                {
                    BattleSystem.instance.AllyTeam.ForceDraw(skill);
                }
            }
            //foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills_UsedDeck)
            //{
            //    if (skill == this.MySkill)
            //    {
            //        BattleSystem.instance.AllyTeam.ForceDraw(skill);
            //    }
            //}
            yield break;
        }
    }
}
