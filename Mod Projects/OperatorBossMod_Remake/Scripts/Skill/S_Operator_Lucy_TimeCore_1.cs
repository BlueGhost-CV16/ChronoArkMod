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
    /// 入侵核心
    /// 场上有时空核心、狩猎系统、惩罚系统存在时无法使用。
    /// 每回合开始时，从弃牌堆、抽牌堆抽取此技能。
    /// 使用时召唤2个时空核心。
    /// 击杀奖励：摧毁核心技能。
    /// 只要该技能存在于弃牌堆、抽牌堆、手牌。每回合结束时，黑雾回合-1。
    /// 阻止黑雾到来，拖延时间模块的启动速度。
    /// </summary>
    public class S_Operator_Lucy_TimeCore_1 : Skill_Extended, IP_PlayerTurn_Operator, IP_TurnEnd_Operator
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        private List<string> Enemy_List = new List<string>()
		{
			"Operator_Phase3Ex_Outside" ,
            "Operator_Phase3Ex_Inside" ,
            "Operator_TimeCore"
        };
		public bool Enemy_Check()
		{
			foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars_Vanish)
			{
				if (Enemy_List.Contains(battleChar.Info.KeyData))
				{
					return true;
				}
			}
			return false;
		}
        public override bool Terms()
        {
            return !this.Enemy_Check();
        }
        public void PlayerTurn_Operator()
        {
            BattleSystem.instance.AllyTeam.ForceDraw(this.MySkill);
        }
        public void TurnEnd_Operator()
        {
            if (this.MySkill.GetIsSkillinHand || this.MySkill.GetIsSkillinDeck || this.MySkill.GetIsSkillinUsedDeck)
            {
                BattleSystem.instance.FogTurn--;
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInput(OperatorText.LucyBattle1(BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Find((BattleChar a) => a.Info.KeyData == "Boss_Operator")));
            BattleSystem.instance.CreatEnemy("Operator_TimeCore", new Vector3(-6f, -1f, 7f), true).
              BuffAdd("B_Operator_TimeCore_1", BattleSystem.instance.AllyTeam.LucyChar, true);
            BattleSystem.instance.CreatEnemy("Operator_TimeCore", new Vector3(6f, -1f, 7f), true).
              BuffAdd("B_Operator_TimeCore_1", BattleSystem.instance.AllyTeam.LucyChar, true);
        }
    }
}