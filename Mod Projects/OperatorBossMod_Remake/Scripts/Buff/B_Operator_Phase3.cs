using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.AI;

namespace OperatorBossMod_Remake
{
    public class B_Operator_Phase3 : OperatorBaseBuffPhase3, IP_HealChange, IP_DamageChange, IP_Dead, IP_SkillUse_User, IP_PlayerTurn//, IP_SomeOneDead
    {
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", this.Used ? "已触发" : "未触发");
        }
        public void HealChange(BattleChar Healer, BattleChar HealedChar, ref int HealNum, bool Cri, ref bool Force)
        {
            if (Healer != this.MyChar.GetBattleChar && HealedChar == this.MyChar.GetBattleChar)
            {
                HealNum = 0;
            }
        }
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (Target != Inside)
            {
                return 0;
            }
            return Damage;
        }
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //}
        public void Dead()
        {
            foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
            {
                if (battleChar.Info.KeyData == "Operator_Phase3Ex_Inside")
                {
                    battleChar.Dead();
                }
            }
        }
        public new void SomeOneDead(BattleChar DeadChar)
        {
            base.SomeOneDead(DeadChar);
            if (Inside == null || (Inside?.IsDead ?? false))
            {
                SelfDestroy();
            }
        }
        private bool Used = false;
        public void Turn()
        {
            this.Used = false;
        }
        public void SkillUse(Skill SkillD, List<BattleChar> Targets)
        {
            if (!this.Used && SkillD.Master == this.MyChar.GetBattleChar)
            {
                this.Used = true;
                BattleSystem.instance.AllyTeam.AP += SkillD.UsedApNum;
            }
        }
    }

}

