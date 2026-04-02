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
    /// 芙蓉石的终焉轮回
    /// 攻击时造成伤害的30%转化为体力值。
    /// 自身的所有技能可以在无法行动状态下使用。
    /// 每回合开始时，清空自身的血量（保持体力极限）。
    /// </summary>
    public class B_Koakuma_P_5_2 : Buff, IP_SkillUse_Target, IP_PlayerTurn_1, IP_Draw
    {

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusPerStat.Damage = 30;
        }
        public override void BuffStat()
        {
            base.BuffStat();
            if (BattleSystem.instance != null)
            {
                this.ExtendAdd();
            }
        }
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (DMG != 0 && Misc.PerToNum(DMG, 30f) >= 1f)
            {
                this.BChar.Heal(this.BChar, Misc.PerToNum(DMG, 30f), false);
            }
        }
        public void Turn1()
        {
            this.BChar.HPToZero();
        }
        public IEnumerator Draw(Skill Drawskill, bool NotDraw)
        {
            this.ExtendAdd();
            yield return new WaitForFixedUpdate();
        }
        void ExtendAdd()
        {
            foreach(Skill skill in BattleSystem.instance.AllyTeam.Skills)
            {
                if (skill.Master == this.BChar && skill.ExtendedFind<SE_Koakuma_P_5_2>() == null)
                {
                    skill.ExtendedAdd("SE_Koakuma_P_5_2");
                }
            }
        }
    }
}