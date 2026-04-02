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
namespace OperatorBossMod_Remake
{
	/// <summary>
	/// 增加最大法力值
	/// </summary>
    public class B_Operator_TimeCore_Lucy_1 : Buff
    {
        public override void Init()
        {
            base.Init();
            if (base.StackNum >= 2)
            {
                Skill skill1 = Skill.TempSkill("S_Operator_Lucy_1", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
                skill1.Master = BattleSystem.instance.AllyTeam.LucyChar;
                BattleSystem.instance.AllyTeam.Add(skill1, true);
                this.SelfDestroy();
            }
        }
    }
}