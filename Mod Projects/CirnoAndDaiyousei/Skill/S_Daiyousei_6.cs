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
using System.Security.Cryptography;
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 无名「无名妖精的赠礼」
	/// 这个技能的费用为x，展示2x个这个技能以外的自己的技能，挑选其中的x张加入手牌，并使其获得费用-x，2x个回合后弃牌，放逐。（X为本回合内触发过的“大酱的照料”的友方角色数的一半）
	/// </summary>
    public class S_Daiyousei_6 : Skill_Extended
    {
        private bool Flag;
        public override void BattleStartDeck(List<Skill> Skills_Deck)
        {
            if (BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Daiyousei_EX());
            }
        }
        public override bool Terms()
        {
            return this.Flag;
        }
        //public override string DescExtended(string desc)
        //{
        //    string text = "";
        //    if (BattleSystem.instance != null)
        //    {
        //        BV_Daiyousei_EX customValue = BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>();
        //        Del_count = BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().HealedChar.Count / 2;
        //        if (customValue.HealedChar.Count > 0)
        //        {
        //            foreach(BattleChar battleChar in customValue.HealedChar)
        //            {
        //                text = ((text == "") ? text : (text + ",")) + battleChar.Info.Name;
        //            }
        //        }
        //    }
        //    return base.DescExtended(desc).Replace("&a", text).Replace("&b", Del_count.ToString());
        //}
        //public override void HandInit()
        //{
        //	this.APChange = 0;
        //}
        private int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
        	this.Fixed_count += 1;
        	if (this.Fixed_count >= 20 && BattleSystem.instance != null)
        	{
        		this.Fixed_count = 0;
        		foreach(BattleChar battleChar in  BattleSystem.instance.AllyList)
                {
                    if (!battleChar.BuffFind("B_Daiyousei_0"))
                    {
                        this.Flag = false;
                        return;
                    }
                }
                this.Flag = true;
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (BChar.MyTeam.Skills_UsedDeck.Count > 0)
            {
                CustomMethods.SunkedSkill(this.BChar, BChar.MyTeam.Skills_UsedDeck.Count, 1, null, true, false, "CharacterDraw");
            }
            //List<Skill> list = new List<Skill>();
            //List<Skill> list1 = new List<Skill>();
            //List<GDESkillData> list2 = new List<GDESkillData>();
            //base.SkillUseSingle(SkillD, Targets);
            //Healed_count = BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().HealedChar.Count / 2 * 3;
            //if (Healed_count > 0)
            //{
            //    Del_count = BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().HealedChar.Count / 2;
            //    if (Del_count > 0)
            //    {
            //        //Skill_Extended skill_Extended = new Skill_Extended();
            //        //skill_Extended.APChange = -1 * Healed_count / 2;
            //        CustomMethods.SunkedSkill(this.BChar, Healed_count, Del_count, null, false, false, "B_Daiyousei_0");
            //    }
            //    //foreach (Skill skill in this.BChar.MyTeam.Skills_UsedDeck)
            //    //{
            //    //    if (!skill.Master.IsLucyNoC && !skill.MySkill.Rare)
            //    //    {
            //    //        list.Add(skill);
            //    //    }
            //    //}
            //    //for (int i = 0; i < Healed_count; i++)
            //    //{
            //    //    if (list.Count != 0)
            //    //    {
            //    //        Skill item = list.Random(this.BChar.GetRandomClass().Main);
            //    //        list.Remove(item);
            //    //        list1.Add(item);
            //    //    }
            //    //}
            //    //skillList.AddRange(list1);
            //    //Del_count = Healed_count / 2;
            //    //if (Del_count > skillList.Count)
            //    //{
            //    //    Del_count = skillList.Count;
            //    //}
            //    //BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skillList, new SkillButton.SkillClickDel(this.Del), "请选择置入牌库底的技能", true));
            //    //for (int i = 0; i < Healed_count; i++)
            //    //{
            //    //    GDESkillData gDESkillData = list2.Random(BChar.GetRandomClass().Main);
            //    //    list2.Remove(gDESkillData);
            //    //    list.Add(Skill.TempSkill(gDESkillData.Key, BChar, BChar.MyTeam));
            //    //    list[i].isExcept = true;
            //    //    Skill_Extended skill_Extended = new Skill_Extended();
            //    //    list[i].APChange = -1 * Healed_count / 2;
            //    //    list[i].AutoDelete = Healed_count;
            //    //    list[i].ExtendedAdd(skill_Extended);
            //    //}
            //    //skillList.AddRange(list);
            //    //Del_count = Healed_count / 2;
            //    //BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skillList, Del, "", back: false));
            //}
            //foreach (GDESkillData item in PlayData.ALLSKILLLIST)
            //{
            //    if ((item.User == BChar.Info.KeyData || item.Category.Key == GDEItemKeys.SkillCategory_PublicSkill) && !item.Disposable && (item.HealSkill || item.Effect_Target.HEAL_Per >= 1))
            //    {
            //        list2.Add(item);
            //    }
            //}
            //BattleSystem.DelayInputAfter(this.Del1(list2));
        }
        //public void Del(SkillButton Mybutton)
        //{
        //    Del_count--;
        //    skillList.Remove(Mybutton.Myskill);
        //    Skill skill = Skill.TempSkill(Mybutton.Myskill.MySkill.Key);
        //    Skill_Extended skill_Extended = new Skill_Extended();
        //    skill_Extended.APChange = -1 * Healed_count / 2;
        //    //skill.AutoDelete = Healed_count;
        //    skill.ExtendedAdd(skill_Extended);
        //    BattleSystem.DelayInput(CustomMethods.I_SkillBackToDeck(skill));
        //    if (Del_count > 0)
        //    {
        //        BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skillList, new SkillButton.SkillClickDel(this.Del), "请选择置入牌库底的技能", true));
        //    }
        //    //Debug.Log("选了！");
        //}
        //public IEnumerator Del1(List<GDESkillData> list)
        //{
        //    yield return null;
        //    GDESkillData gDESkillData = list.Random(BChar.GetRandomClass().Main);
        //    Skill skill = Skill.TempSkill(gDESkillData.Key, BChar, BChar.MyTeam);
        //    skill.isExcept = true;
        //    skill.AutoDelete = 2;
        //    BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
        //    yield break;
        //}
        //private List<Skill> skillList = new List<Skill>();
        //private int Healed_count = 0;
        //private int Del_count = 0;
    }
}