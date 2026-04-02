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
using Object = UnityEngine.Object;
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 自然「四季轮回」
	/// 从弃牌堆中挑选1个技能，置于牌库底。
	/// 抽取1个技能。
	/// 给予所有友军1层“大酱的照料”。
	/// 将此牌置于牌库底。
	/// 再起：本回合内“大酱的照料”被消耗了。
	/// </summary>
    public class S_Daiyousei_R_1: SkillExtended_Daiyousei, IP_TurnEndSunked_1
    {
        //public override void Init()
        //{
        //    base.Init();
        //    this.OnePassive = true;
        //}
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
        public void TurnEndSunked1()
        {
            //Debug.Log("回合结束！");
            if (BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().HealedNum >= 3 && !this.MySkill.BasicSkill && !BattleSystem.instance.AllyTeam.Skills.Contains(this.MySkill))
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
            this.MySkill.isExcept = true;
        }
        public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingleAfter(SkillD, Targets);
            //List<Skill> list = new List<Skill>();
            //list.AddRange(BChar.MyTeam.Skills_UsedDeck);
            //for (int i = 0; i < list.Count; i++)
            //{
            //    if (list[i].MySkill.KeyID == "S_Daiyousei_R_1")
            //    {
            //        list.RemoveAt(i);
            //        i--;
            //    }
            //}
            if (BChar.MyTeam.Skills_UsedDeck.Count > 0)
            {
                CustomMethods.SunkedSkill(this.BChar, BChar.MyTeam.Skills_UsedDeck.Count, 1, null, true, true);
                //BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, new SkillButton.SkillClickDel(this.Del),
                //  ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/SunkedSkillDes"), true));
            }
            BattleSystem.DelayInputAfter(this.Del1());
            Skill skill = this.MySkill.CloneSkill(true, this.BChar);
            skill.isExcept = false;
            //if (!this.MySkill.isExcept && !this.MySkill.Disposable)
            //{
            if (!this.MySkill.FreeUse)
            {
                //BattleSystem.DelayInputAfter(this.Del2());
                BattleSystem.DelayInputAfter(CustomMethods.I_SkillBackToDeck(skill));
            }
            //}
        }
        public void Del(SkillButton Mybutton)
        {
            BattleSystem.DelayInput(CustomMethods.I_SkillBackToDeck(Mybutton.Myskill));
            //BattleSystem.instance.AllyTeam.Skills_UsedDeck.Remove(Mybutton.Myskill);
            //BattleSystem.instance.AllyTeam.Skills_Deck.Insert(BattleSystem.instance.AllyTeam.Skills_Deck.Count - 1, Mybutton.Myskill);
            //Debug.Log("选了！");
        }
        public IEnumerator Del1()
        {
            BattleSystem.instance.AllyTeam.Draw(1);
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                battleChar.BuffAdd("B_Daiyousei_0", this.BChar);
            }
            yield return new WaitForSecondsRealtime(0.1f);
            yield break;
        }
        //public IEnumerator Del2()
        //{
        //    yield return new WaitForSecondsRealtime(0.1f);
        //    //bool freeuse = true;
        //    List<Skill> l = new List<Skill>();
        //    l.AddRange(BattleSystem.instance.AllyTeam.Skills);
        //    foreach (Skill s in l)
        //    {
        //        if (s.CharinfoSkilldata == MySkill.CharinfoSkilldata && MySkill.MySkill.KeyID == s.MySkill.KeyID)
        //        {
        //            BattleSystem.instance.AllyTeam.Skills.Remove(MySkill);
        //            //freeuse = false;
        //        }
        //    }
        //    l.Clear();
        //    l.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
        //    foreach (Skill s in l)
        //    {
        //        if (s.CharinfoSkilldata == MySkill.CharinfoSkilldata && MySkill.MySkill.KeyID == s.MySkill.KeyID)
        //        {
        //            BattleSystem.instance.AllyTeam.Skills_Deck.Remove(MySkill);
        //            //freeuse = false;
        //        }
        //    }
        //    l.Clear();
        //    l.AddRange(BattleSystem.instance.AllyTeam.Skills_UsedDeck);
        //    foreach (Skill s in l)
        //    {
        //        if (s.CharinfoSkilldata == MySkill.CharinfoSkilldata && MySkill.MySkill.KeyID == s.MySkill.KeyID)
        //        {
        //            BattleSystem.instance.AllyTeam.Skills_UsedDeck.Remove(MySkill);
        //            //freeuse = false;
        //        }
        //    }
        //    //if (!freeuse)
        //    //{
        //        BattleSystem.instance.AllyTeam.Skills_Deck.Insert(BattleSystem.instance.AllyTeam.Skills_Deck.Count - 1, MySkill);
        //        //BattleTeam.DeckInputAni(MySkill);
        //    //}
        //    yield return (object)new WaitForSecondsRealtime(0.1f);
        //}
    }
}