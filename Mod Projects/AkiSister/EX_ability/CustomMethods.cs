using ChronoArkMod;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AkiSister
{
    public static class CustomMethods
    {
        /*[Description("此函数除了BattleSystem自带的IReturn，还额外获取了包括牌库和弃牌库中的技能的接口")]
        public static List<T> GetAll_IP_InBattle<T>() where T : class
        {
            List<T> list = new List<T>();
            if ((object)BattleSystem.instance == null)
            {
                return list;
            }
            List<T> collection = BattleSystem.instance.IReturn<T>();
            List<Skill> list2 = new List<Skill>();
            list2.AddRange(BattleSystem.instance.AllyTeam?.Skills_Deck);
            list2.AddRange(BattleSystem.instance.AllyTeam?.Skills_UsedDeck);
            for (int i = 0; i < list2.Count; i++)
            {
                Skill skill = list2[i];
                if (skill == null || skill.AllExtendeds == null)
                {
                    continue;
                }
                for (int j = 0; j < skill.AllExtendeds.Count; j++)
                {
                    if (skill.AllExtendeds[j] is T item)
                    {
                        list.Add(item);
                    }
                }
            }
            list.AddRange(collection);
            return list.Distinct().ToList();
        }
        [Description("将技能洗回牌库底 但是 放逐技能依然被放逐或者，canExceptBack = true，则放逐技能也回牌库。")]
        public static IEnumerator I_SkillBackToDeck(Skill skill, int index = -1, bool canExceptBack = false)
        {
            if (skill == null || BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
            {
                yield break;
            }
            if (skill.GetIsSkillinHand)
            {
                if (skill.MyButton == null || skill.MyButton.IsNowCasting)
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
        }*/
        [Description("闪避率计算")]
        public static float AkiSister_StatDodge(Character __instance)
        {
            //BasicMethods.USTDebug.Log((__instance != null).ToString());
            Stat stat = new Stat();
            PerStat perStat = new PerStat();
            stat += PlayData.TSavedata.PartyPlusStat;
            if (PlayData.TSavedata.SpRule != null)
            {
                stat += PlayData.TSavedata.SpRule.PlusStat;
            }
            foreach (Item_Passive item in PlayData.Passive)
            {
                if (item != null)
                {
                    stat += item.ItemScript.PlusStat;
                }
            }
            for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
            {
                if (PlayData.TSavedata.Party[i] == null || PlayData.TSavedata.Party[i].Equip == null)
                {
                    continue;
                }
                for (int j = 0; j < PlayData.TSavedata.Party[i].Equip.Count; j++)
                {
                    if (__instance.GetData != null && PlayData.TSavedata.Party[i].Equip[j] != null)
                    {
                        (PlayData.TSavedata.Party[i].Equip[j] as Item_Equip).ItemScript.EquipPlusStat_Team(__instance, ref stat, ref perStat);
                    }
                }
            }
            if (__instance.Passive != null)
            {
                stat += __instance.Passive.PlusStat;
            }
            for (int k = 0; k < __instance.Equip.Count; k++)
            {
                if (__instance.Equip[k] != null && __instance.Equip[k] is Item_Equip)
                {
                    Item_Equip item_Equip = __instance.Equip[k] as Item_Equip;
                    if (item_Equip.ItemScript.MyChar == null)
                    {
                        item_Equip.ItemScript.MyChar = __instance;
                        item_Equip.Curse.MyChar = __instance;
                        item_Equip.Curse.Init();
                    }
                    item_Equip.ItemScript.MyChar = __instance;
                    if (!item_Equip.InitFlag)
                    {
                        item_Equip.ItemScript.Init();
                        item_Equip.InitFlag = true;
                    }
                    stat += item_Equip.ItemScript.PlusStat;
                    stat += item_Equip.Enchant.EnchantData.PlusStat;
                    stat += item_Equip.Curse.PlusStat;
                    item_Equip._Isidentify = true;
                }
            }
            BattleChar getBattleChar = __instance.GetBattleChar;
            if (getBattleChar != null && !getBattleChar.NullCheck)
            {
                foreach (Buff buff in getBattleChar.Buffs)
                {
                    stat += buff.PlusStat;
                    stat += buff.ExtraPlusStat;
                }
            }
            return __instance.AllyLevelPlusStat(0).dod + __instance.OriginStat.dod + stat.dod;
        }
    }
}
