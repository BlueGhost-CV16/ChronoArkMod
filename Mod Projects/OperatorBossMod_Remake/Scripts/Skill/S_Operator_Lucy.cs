using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.AI;
using System.Linq;
using TileTypes;
using Spine;

namespace OperatorBossMod_Remake
{
    public class BV_Operator_Lucy_0
    {
        public BV_Operator_Lucy_0()
        {
            this.UseNum = 3;
        }
        public int UseNum;
    }
    public class S_Operator_Lucy_0 : Skill_Extended, IP_PlayerTurn_Operator
    {
        //public override IEnumerator DrawAction()
        //{
        //    //BattleSystem.instance.AllyTeam.Draw();
        //    return base.DrawAction();
        //}
        public override void FixedUpdate()
        {
            if (BattleSystem.instance.GetBattleValue<BV_Operator_Lucy_0>() == null)
            {
                BattleSystem.instance.BattleValues.Add(new BV_Operator_Lucy_0());
            }
            else
            {
                this.Num = BattleSystem.instance.GetBattleValue<BV_Operator_Lucy_0>().UseNum;
            }
            if (this.Num <= 1)
            {
                this.MySkill.Disposable = true;
            }
        }
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", this.Num.ToString());
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (BattleSystem.instance.GetBattleValue<BV_Operator_Lucy_0>().UseNum == 3)
            {
                BattleSystem.DelayInput(OperatorText.LucyVirKill(BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Find((BattleChar a) => a.Info.KeyData == "Boss_Operator")));
            }
            else if (BattleSystem.instance.GetBattleValue<BV_Operator_Lucy_0>().UseNum == 1)
            {
                BattleSystem.DelayInput(OperatorText.LucyVirKill_End(BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Find((BattleChar a) => a.Info.KeyData == "Boss_Operator")));
            }
            BattleSystem.instance.GetBattleValue<BV_Operator_Lucy_0>().UseNum--;
            foreach (BattleChar battleChar in Targets)
            {
                battleChar.BuffRemove("B_Operator_P_1_Alpha", true);
                battleChar.BuffRemove("B_Operator_P_1_Beta", true);
                battleChar.BuffRemove("B_Operator_P_1_Gamma", true);
                //battleChar.BuffReturn("B_Operator_P_1_Alpha", false)?.SelfDestroy();
                //battleChar.BuffReturn("B_Operator_P_1_Beta", false)?.SelfDestroy();
                //battleChar.BuffReturn("B_Operator_P_1_Gamma", false)?.SelfDestroy();
                if (battleChar.HP < battleChar.Recovery)
                {
                    int num = battleChar.Recovery - battleChar.HP;
                    battleChar.Heal(this.MyChar.GetBattleChar, (float)num, false);
                }
            }
        }
        public void PlayerTurn_Operator()
        {
            BattleSystem.instance.AllyTeam.ForceDraw(this.MySkill);
        }
        public int Num = 3;
    }
    public class S_Operator_Lucy_1 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleChar MyBoss = BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Find((BattleChar a) => a.Info.KeyData == "Boss_Operator");
            MyBoss.BuffAdd("B_Operator_Lucy_1", this.MyChar.GetBattleChar, PlusTagPer: 999);
        }
    }
    public class B_Operator_Lucy_1 : Buff, IP_TurnEnd
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.Stun = true;
            BattleSystem.DelayInput(OperatorText.LucyControl(BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Find((BattleChar a) => a.Info.KeyData == "Boss_Operator")));
        }
        public void TurnEnd()
        {
            SelfDestroy();
        }
    }
}