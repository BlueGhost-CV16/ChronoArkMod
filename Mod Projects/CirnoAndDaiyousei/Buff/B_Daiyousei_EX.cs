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
using System.ComponentModel;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;
namespace CirnoAndDaiyousei
{
    /// <summary>
    /// 接口启动隐藏buff
    /// </summary>
    public class B_Daiyousei_EX : Buff, IP_TurnEnd, IP_BattleEnd, IP_SkillUseHand_Team, IP_PlayerTurn
    {
        [Description("此函数除了BattleSystem自带的IReturn，还额外获取了包括牌库和弃牌库中的技能的接口")]
        public static List<T> GetAll_IP_InBattle<T>() where T : class
        {
            List<T> list = new List<T>();
            if ((Object)(object)BattleSystem.instance == (Object)null)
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
        [Description("此函数只获取了弃牌库中的技能的接口")]
        public static List<T> GetHalf_IP_InBattle<T>() where T : class
        {
            List<T> list = new List<T>();
            if ((Object)(object)BattleSystem.instance == (Object)null)
            {
                return list;
            }
            //List<T> collection = BattleSystem.instance.IReturn<T>();
            List<Skill> list2 = new List<Skill>();
            //list2.AddRange(BattleSystem.instance.AllyTeam?.Skills_Deck);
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
            //list.AddRange(collection);
            return list.Distinct().ToList();
        }
        public override void Init()
        {
            base.Init();
            if (BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Daiyousei_EX());
            }
            BV_Daiyousei_EX = BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>();
        }
        public void TurnEnd()
        {
            //foreach (Skill_Extended skill_Extended2 in BattleSystem.instance.AllyTeam.Skills_Deck)
            //{
            //    if (skill_Extended2 is SkillExtended_Daiyousei)
            //    {
            //        BV_Daiyousei_EX.Redraw_EndList.Add(skill_Extended2 as SkillExtended_Daiyousei);
            //    }
            //}
            //Debug.Log("接口回合结束！");
            foreach (IP_TurnEndSunked ip in GetHalf_IP_InBattle<IP_TurnEndSunked>())
            {
                //Debug.Log("发现接口！");
                ip?.TurnEndSunked();
            }
            foreach (IP_TurnEndSunked_1 ip in GetAll_IP_InBattle<IP_TurnEndSunked_1>())
            {
                //Debug.Log("发现接口！");
                ip?.TurnEndSunked1();
            }
            BV_Daiyousei_EX.DredgeDraw();
            BV_Daiyousei_EX.TurnClear();
        }
        public void Turn()
        {
            //BV_Daiyousei_EX.TurnClear();
        }
        public void BattleEnd()
        {
            BV_Daiyousei_EX.BattleClear();
        }
        public void SKillUseHand_Team(Skill skill)
        {
            BV_Daiyousei_EX.UsedNum++;
            //if (skill.Master.IsLucy)
            //{
            //    BV_Daiyousei_EX.NoLucyDraw = false;
            //}
        }
        private BV_Daiyousei_EX BV_Daiyousei_EX;
    }
}