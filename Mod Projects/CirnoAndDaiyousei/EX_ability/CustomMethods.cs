using ChronoArkMod;
using CirnoAndDaiyousei;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CirnoAndDaiyousei
{
    public static class CustomMethods
    {
        [Description("将技能洗回牌库底 但是 放逐技能依然被放逐或者，canExceptBack = true，则放逐技能也回牌库。")]
        public static IEnumerator I_SkillBackToDeck(Skill skill, int index = -1, bool canExceptBack = false)
        {
            if (skill == null || (Object)(object)BattleSystem.instance == (Object)null || BattleSystem.instance.AllyTeam == null)
            {
                yield break;
            }
            if (skill.GetIsSkillinHand)
            {
                if ((Object)(object)skill.MyButton == (Object)null || skill.MyButton.IsNowCasting)
                {
                    yield break;
                }
                BattleTeam allyTeam = BattleSystem.instance.AllyTeam;
                for (int i = 0; i < allyTeam.Skills.Count; i++)
                {
                    if (allyTeam.Skills[i] == skill)
                    {
                        if (!canExceptBack && skill.isExcept)
                        {
                            allyTeam.Skills[i].Except();
                            BattleSystem.instance.ActWindow.Window.GetSkillData(allyTeam);
                            yield return BattleSystem.instance.ActWindow.Window.SkillInstantiate(allyTeam, itsdraw: false);
                            yield break;
                        }
                        allyTeam.Skills.RemoveAt(i);
                        break;
                    }
                }
                Animator mainAni = skill.MyButton.MainAni;
                mainAni?.Play("SkillButton_WasteByother");
                if (!skill.isExcept || canExceptBack)
                {
                    BattleSystem.instance.ActWindow.Skillwin.WasteLightMove(skill.MyButton.MainButton.Trashbutton.transform, skill.MyButton.Myskill);
                    if (index < 0)
                    {
                        allyTeam.Skills_Deck.Add(skill.ExtendedDelete());
                    }
                    else
                    {
                        allyTeam.Skills_Deck.Insert(index, skill.ExtendedDelete());
                    }
                    yield return (object)new WaitForSeconds(0.33f);
                    allyTeam.DeckInputAni(skill);
                }
                yield return (object)new WaitForSeconds(0.33f);
                BattleSystem.instance.ActWindow.Window.GetSkillData(allyTeam);
                yield return BattleSystem.instance.ActWindow.Window.SkillInstantiate(allyTeam, itsdraw: false);
            }
            else
            {
                yield return BattleSystem.instance.AllyTeam._UsedDeckToDeck(skill);
            }
        }
        [Description("探底，返回牌库最底下3张牌")]
        public static List<Skill> Dredge(BattleChar user)
        {
            List<Skill> list = new List<Skill>();
            List<Skill> list2 = new List<Skill>();
            list2.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
            list2.Reverse();
            int num = 0;
            while (num < list2.Count && num < 3)
            {
                list.Add(list2[num]);
                num++;
            }
            if (list.Count > 0)
            {
                list.Reverse();
                BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>().DredgeNum += 1;
                if (!user.IsDead && user.Info.KeyData == "Cirno")
                {
                    if ((CharacterSkinData.SkinCheck(user.Info.KeyData) && CharacterSkinData.GetEnableSkinData(user.Info.KeyData).skinKey == "Cirno_Explorer") || user.BuffFind("B_Cirno_Explorer_Tem"))
                    {
                        user.BuffAdd("B_Cirno_Explorer_0", user);
                    }
                    //if (PlayData.TSavedata.GetCustomValue<DaiyouseiSkinCustomValue>()?.CirnoSkin == true)
                    //{
                    //    user.BuffAdd("B_Cirno_Explorer_0", user);
                    //}
                }
                //BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, new SkillButton.SkillClickDel(CustomMethods.Dredge_Del), "请选择置于牌库顶的技能。", true));
            }
            return list;
        }
        public static void Dredge_Del(SkillButton Mybutton)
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
            new WaitForSecondsRealtime(0.1f);
        }
        [Description("回收，user用以调用随机数序列，showNum是展示的卡牌，chooseNum是选择的次数，LucyNoc为false时不计入露西抽牌，Rare为false时不计入稀有技能，add_Extended为给予回收的卡牌的扩展")]
        public static void SunkedSkill(BattleChar user, int showNum = 3, int chooseNum = 1, BattleChar Target = null, bool LucyNoC = false, bool Rare = false, string ex_doing = null)
        {
            if (showNum == 0 || chooseNum == 0)
            {
                return;
            }
            List<Skill> list = new List<Skill>();
            skillList.Clear();
            User = user;
            ShowNum = showNum;
            ChooseNum = chooseNum;
            EX_doing = ex_doing;
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills_UsedDeck)
            {
                if ((Target == null || skill.Master == Target) && (!skill.Master.IsLucyNoC || LucyNoC) && (!skill.MySkill.Rare || Rare))
                {
                    list.Add(skill);
                }
            }
            for (int i = 0; i < ShowNum; i++)
            {
                if (list.Count != 0)
                {
                    Skill item = list.Random(user.GetRandomClass().Main);
                    list.Remove(item);
                    skillList.Add(item);
                }
            }
            if (ChooseNum > skillList.Count)
            {
                ChooseNum = skillList.Count;
            }
            if (skillList.Count > 0)
            {
                BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skillList, new SkillButton.SkillClickDel(CustomMethods.ReDraw_Del),
                  ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/SunkedSkillDes"), true));
            }
        }
        public static void ReDraw_Del(SkillButton Mybutton)
        {
            ChooseNum--;
            if (Mybutton != null)
            {
                skillList.Remove(Mybutton.Myskill);
                switch (EX_doing)
                {
                    case "B_Daiyousei_0":
                        if (!Mybutton.Myskill.Master.IsLucyC)
                        {
                            Mybutton.Myskill.Master.BuffAdd("B_Daiyousei_0", User);
                        }
                        break;
                    case "CharacterDraw":
                        BattleSystem.instance.AllyTeam.CharacterDraw(Mybutton.Myskill.Master);
                        break;
                    default:
                        break;
                }
                BattleSystem.DelayInput(CustomMethods.I_SkillBackToDeck(Mybutton.Myskill));
            }
            if (ChooseNum > 0)
            {
                BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skillList, new SkillButton.SkillClickDel(CustomMethods.ReDraw_Del),
                  ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/SunkedSkillDes"), true));
            }
            //Debug.Log("选了！");
        }
        [Description("再起")]
        public static void Redraw_End(SkillExtended_Daiyousei Redraw)
        {
            Redraw.Redraw_EndDraw();
        }
        public static void Redraw_End1(SkillExtended_Daiyousei Redraw)
        {
            Redraw.Redraw_EndDraw1();
        }
        public static void Redraw_End_Del(SkillButton MyButton)
        {
            foreach (Skill_Extended skill_Extended in MyButton.Myskill.AllExtendeds)
            {
                if (skill_Extended is SkillExtended_Daiyousei)
                {
                    CustomMethods.Redraw_End(skill_Extended as SkillExtended_Daiyousei);
                    break;
                }
            }
        }
        private static List<Skill> skillList = new List<Skill>();
        private static int ShowNum = 0;
        private static int ChooseNum = 0;
        private static string EX_doing = null;
        private static BattleChar User = null;
    }
}
