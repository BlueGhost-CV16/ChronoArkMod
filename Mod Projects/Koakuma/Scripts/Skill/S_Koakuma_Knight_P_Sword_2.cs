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
    /// 碑鸣「天琴座镇魂曲」
    /// 放逐目标技能，召唤 1 个「亡灵之书」，并使其以倒计时 2 释放同名技能。
    /// </summary>
    public class S_Koakuma_Knight_P_Sword_2 : Skill_Extended, IP_ParticleOut_After
    {
        BV_Koakuma_Knight_P_Sword_2 MainP;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            if (BattleSystem.instance != null)
            {
                if (BattleSystem.instance.GetBattleValue<BV_Koakuma_Knight_P_Sword_2>() == null)
                {
                    //Debug.Log("新建BV");
                    BattleSystem.instance.BattleValues.Add(new BV_Koakuma_Knight_P_Sword_2());
                }
                MainP = BattleSystem.instance.GetBattleValue<BV_Koakuma_Knight_P_Sword_2>();
            }
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (BattleSystem.instance.GetBattleValue<BV_Koakuma_Knight_P_Sword_2>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Koakuma_Knight_P_Sword_2());
            }
            MainP = BattleSystem.instance.GetBattleValue<BV_Koakuma_Knight_P_Sword_2>();
            if (this.BChar.MagicPower_Change(-5))
            {
                MainP.magic = true;
            }
        }
        public IEnumerator ParticleOut_After(Skill SkillD, List<BattleChar> Targets)
        {
            new WaitForSecondsRealtime(0.5f);
            if (MainP == null)
            {
                if (BattleSystem.instance.GetBattleValue<BV_Koakuma_Knight_P_Sword_2>() == null)
                {
                    //Debug.Log("新建BV");
                    BattleSystem.instance.BattleValues.Add(new BV_Koakuma_Knight_P_Sword_2());
                }
                MainP = BattleSystem.instance.GetBattleValue<BV_Koakuma_Knight_P_Sword_2>();
            }
            Skill_Extended skill_Extended = this.MySkill.ExtendedFind<SE_Koakuma_Knight_P_Sword_2>() ?? this.MySkill.ExtendedAdd_Battle("SE_Koakuma_Knight_P_Sword_2");
            if (MainP.hit_count < 3)
            {
                MainP.hit_count++;
                int num = (skill_Extended as SE_Koakuma_Knight_P_Sword_2).plusPerDamage;
                double num1 = Targets[0].MyRightCharReturn() == Targets[0] ? 0.77 : 1;
                double num2 = MainP.magic ? 1.37 : 1;
                (skill_Extended as SE_Koakuma_Knight_P_Sword_2).plusPerDamage = (int)((77 + num) * num1 * num2 - 77);
                (skill_Extended as SE_Koakuma_Knight_P_Sword_2).Init();
                this.BChar.ParticleOut(this.MySkill, Targets[0].MyRightCharReturn());
            }
            else
            {
                MainP.Clear();
                (skill_Extended as SE_Koakuma_Knight_P_Sword_2).plusPerDamage = 0;
                (skill_Extended as SE_Koakuma_Knight_P_Sword_2).Init();
            }
            yield return null;
        }
    }
}