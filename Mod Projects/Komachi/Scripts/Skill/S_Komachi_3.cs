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
namespace Komachi
{
	/// <summary>
	/// 斩断留念之镰
	/// 命中没有行动倒计时的敌人时，自身每有1点距离，额外造成攻击力20%的伤害。
	/// 距离8-10：当此技能的暴击率超过100%时，技能伤害按照超出的暴击率百分比增加。
	/// </summary>
    public class S_Komachi_3 : Skill_Extended_Komachi, IP_DamageChange_sumoperation
    {
        public override void Init()
        {
            base.Init();
            base.Distance_Left = 8;
            base.Distance_Right = 10;
        }
        public override void Special_PointerEnter(BattleChar Char)
        {
            base.Special_PointerEnter(Char);
            if ((Char as BattleEnemy)?.SkillQueue.Count == 0)
            {
                this.SkillBasePlusPreview.Target_BaseDMG = (int)(this.BChar.GetStat.atk * 0.2f * MainP.Distance_Max());
            }
            else
            {
                this.SkillBasePlusPreview.Target_BaseDMG = 0;
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if ((Targets[0] as BattleEnemy)?.SkillQueue.Count == 0)
            {
                this.SkillBasePlus.Target_BaseDMG = (int)(this.BChar.GetStat.atk * 0.2f * MainP.Distance_Max());
            }
            else
            {
                this.SkillBasePlus.Target_BaseDMG = 0;
            }
        }
        public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
        {
            if (Distance_Changed)
            {
                float num = (float)this.MySkill.GetCriPer(Target, 0);
                int num2 = 0;
                if (num > 100f)
                {
                    num2 = (int)(num - 100f);
                }
                if (num2 > 0)
                {
                    PlusDamage = BattleChar.CalculationResult((float)Damage, num2, 0);
                }
            }
        }
    }
}