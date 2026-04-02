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
namespace Mokou
{
	/// <summary>
	/// 神宝「无限的生命之泉」
	/// 优先攻击不处于无法行动状态的敌人。
	/// </summary>
    public class S_Kaguya_4_0:Skill_Extended, IP_TargetAI
    {
        public override void Init()
        {
            base.Init();
        }
        public List<BattleChar> TargetAI(BattleEnemy MyBchar)
        {
            List<BattleChar> list = new List<BattleChar>();
            List<BattleChar> list2 = new List<BattleChar>();
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (!battleChar.BuffFind(GDEItemKeys.Buff_B_Common_Rest, false))
                {
                    //Debug.Log("发现未处于眩晕的友方");
                    list.Add(battleChar);
                }
            }
            int num = 0;
            if (list.Count > 1)
            {
                num = UnityEngine.Random.Range(0, list.Count - 1);
                list2.Add(list[num]);
            }
            else
            {
                num = 0;
                list2.Add(BattleSystem.instance.AllyList[0]);
            }
            //list2.Add(list[num]);
            //if (list.Count == 0)
            //{
            //    Debug.Log("友方全部处于眩晕中");
            //}
            return list2;
        }
    }
}