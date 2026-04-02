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
using NLog.Targets;
using System.Diagnostics;
namespace Komachi
{
    /// <summary>
    /// 回旋之镰
    /// 同时攻击所有行动倒计时为0或1的敌人。
    /// 如果目标的行动倒计时为0，给予其[缴械]减益。（缴械，弱化，持续无限，攻击力-15%，无法减少体力极限，行动后解除）
    /// 距离0-3（？）：敌人进行攻击时，可以选择支付相当于该技能消耗的法力值（不计入过载），对其释放该技能（不产生过载）。
    /// </summary>
    public class S_Komachi_1 : Skill_Extended_Komachi
    {
        public override void Init()
        {
            base.Init();
            base.Distance_Left = 0;
            base.Distance_Right = 3;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (Targets[0] is BattleEnemy)
            {
                foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
                {
                    if (enemy != Targets[0] && enemy.SkillQueue.Count != 0 && (enemy.SkillQueue[0].CastSpeed == 0 || enemy.SkillQueue[0].CastSpeed == 1))
                    {
                        Targets.Add(enemy);
                        //if (enemy.SkillQueue[0].CastSpeed == 0)
                        //{
                        //    enemy.BuffAdd("B_Komachi_1", this.BChar);
                        //}
                    }
                }
            }
            base.SkillUseSingle(SkillD, Targets);
        }
    }
}