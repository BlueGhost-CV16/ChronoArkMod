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
namespace Koakuma
{
    /// <summary>
    /// 「翡翠之排挤原理」
    /// 释放时，同时对目标右边的角色释放。
    /// </summary>
    public class S_Koakuma_P_0_1 : Skill_Extended_SelectBook
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (Targets[0].Info.Ally)
            {
                if (BattleSystem.instance.AllyList.Count == 1)
                {
                    return;
                }
                int num = 0;
                for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
                {
                    if (BattleSystem.instance.AllyTeam.AliveChars[i] == Targets[0])
                    {
                        num = i;
                    }
                }
                List<BattleAlly> allyList = BattleSystem.instance.AllyList;
                List<BattleChar> list = new List<BattleChar>();
                if (allyList.Count > num + 1)
                {
                    list.Add(allyList[num + 1]);
                }
                else
                {
                    list.Add(allyList[0]);
                }
                if (list.Count != 0)
                {
                    Targets.AddRange(list);
                }
            }
            else if (BattleSystem.instance.EnemyList.Count != 1)
            {
                int Mynum = 0;
                List<BattleEnemy> list2 = (Targets[0] as BattleEnemy).EnemyPosNum(out Mynum);
                List<BattleChar> list3 = new List<BattleChar>();
                if (list2.Count > Mynum + 1)
                {
                    list3.Add(list2[Mynum + 1]);
                }
                else
                {
                    list3.Add(list2[0]);
                }
                if (list3.Count != 0)
                {
                    Targets.AddRange(list3);
                }
            }
        }
    }
}