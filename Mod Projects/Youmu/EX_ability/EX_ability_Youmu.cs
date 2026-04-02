using GameDataEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using UnityEngine;

namespace Youmu
{
    public static class EX_ability_Youmu
    {
        [Description("消耗符卡层数")]
        public static void SpellCardChange(int num, BattleChar user)
        {
            //UnityEngine.Debug.Log("进入SpellCardChange");
            if (user.BuffFind("B_Youmu_P"))
            {
                (user.BuffReturn("B_Youmu_P") as B_Youmu_P).Spell_Card_Change(num);
            }
            //foreach (IP_SCUsed ip in BattleSystem.instance.IReturn<IP_SCUsed>())
            //{
            //    //Debug.Log("发现接口！");
            //    ip?.SCUsed(num);
            //}
            //BattleSystem.DelayInput(EX_ability_Youmu.Draw_Youmu());
        }
        [Description("消耗符卡层数时抽取肘击（已作废）")]
        public static IEnumerator Draw_Youmu()
        {
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills_Deck)
            {
                if (skill.MySkill.KeyID == "S_Youmu_0")
                {
                    BattleSystem.instance.AllyTeam.ForceDraw(skill);
                }
            }
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills_UsedDeck)
            {
                if (skill.MySkill.KeyID == "S_Youmu_0")
                {
                    BattleSystem.instance.AllyTeam.ForceDraw(skill);
                }
            }
            yield break;
        }
        [Description("检查符卡层数")]
        public static bool CheckCard(int num, BattleChar user)
        {
            if (user.BuffFind("B_Youmu_P"))
            {
                return (user.BuffReturn("B_Youmu_P") as B_Youmu_P).Spell_Card_Check(num);
                //if (user.BuffReturn("B_Youmu_P").StackNum >= num)
                //{
                //    return true;
                //}
            }
            return false;
        }
        [Description("幽幽子战中幽灵位置改变")]
        public static IEnumerator CreateNewGhost()
        {
            yield return new WaitForFixedUpdate();
            if (BattleEvent_Yuyuko.occupiedPositions.Count < 8)
                //BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Count < 5)
            {
                yield return BattleSystem.instance.CreatEnemy("Enemy_Yuyuko_Ghost", EX_ability_Youmu.GhostPosSet("Enemy_Yuyuko_Ghost"), true, false);
            }
            yield break;
        }
        public static void PositionChange(BattleChar Input)
        {
            BattleSystem.DelayInputAfter(Del());
        }
        static IEnumerator Del()
        {
            if (BattleEvent_Yuyuko.Boss != null && BattleEvent_Yuyuko.MainP != null)
            {
                List<BattleEnemy> list = BattleSystem.instance.EnemyList.FindAll((BattleEnemy i) => i.Info.KeyData == "Enemy_Yuyuko_Ghost");
                if (list != null && list.Count > 0)
                {
                    for (int l = 0; l < list.Count; l++)
                    {
                        list[l].PosObject.GetComponent<SmoothMove>().Move(Yuyuko_Position.Position_List[l]);
                        list[l].PosObject.GetComponent<SmoothMove>().enabled = true;
                    }
                }
            }
            yield break;
        }
        public static Vector3 GhostPosSet(string MobName)
        {
            if (BattleEvent_Yuyuko.MainP != null && BattleEvent_Yuyuko.MainP.Phase != 3)
            {
                int num = 0;
                for (num = 0; BattleEvent_Yuyuko.occupiedPositions.Any((Yuyuko_Position i) => i.PosNum == num); num++)
                {
                }
                return Yuyuko_Position.Position_List[num];
            }
            return Vector3.zero;
        }
        [Description("此函数除了BattleSystem自带的IReturn，还额外获取了包括牌库和弃牌库中的技能的接口")]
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
    }
}
