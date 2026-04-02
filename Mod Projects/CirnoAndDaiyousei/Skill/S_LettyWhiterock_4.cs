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
namespace CirnoAndDaiyousei
{
    /// <summary>
    /// 怪符「Table Turning」
    /// 该技能的治疗量增加X*5%。
    /// X为所有敌人拥有的[寒气]减益层数。
    /// </summary>
    public class S_LettyWhiterock_4 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            int num = 0;
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                num += battleChar.BuffReturn("B_LettyWhiterock_T_0")?.StackNum ?? 0;
            }
            this.PlusSkillPerFinal.Heal = 5 * num;
        }
    }
}