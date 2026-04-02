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
namespace Mokou
{
	/// <summary>
	/// 难题「燕的子安贝　-永命线-」
	/// 每回合结束时，如果本回合内造成的伤害大于150，则解除所有友军的眩晕debuff与辉夜的“无限的生命之泉”buff；反之眩晕1个友方角色。
	/// </summary>
    public class S_Kaguya_4_S:Skill_Extended//, IP_PlayerTurn_1
    {
        public bool MainBuffCheck()
        {
            foreach (BattleChar b in BattleSystem.instance.EnemyTeam.AliveChars)
            {
                if (b.Info.KeyData == "Kaguya")
                {
                    Kaguya = b;
                }
            }
            if (this.MainBuff == null)
            {
                this.MainBuff = (Kaguya.BuffReturn("B_Kaguya_S_4", false) as B_Kaguya_S_4);
            }
            return this.MainBuff != null;
        }
        public override void HandInit()
        {
            base.HandInit();
            this.OnePassive = true;
            if (this.MySkill.GetIsSkillinHand)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
                {
                    if (battleChar.Info.KeyData == "Kaguya" && !battleChar.BuffFind("B_Kaguya_S_4"))
                    {
                        battleChar.BuffAdd("B_Kaguya_S_4", battleChar, false, 0, false, -1, false);
                    }
                    if (battleChar.Info.KeyData == "Kaguya" && !battleChar.BuffFind("B_Kaguya_S_4_0"))
                    {
                        battleChar.BuffAdd("B_Kaguya_S_4_0", battleChar, false, 0, false, -1, false);
                    }
                }
            }
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.MainBuffCheck();
            this.SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
        }
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", this.MainBuff.Dmg_num.ToString()).Replace("&b", (Kaguya.Info.get_stat.maxhp * 0.2).ToString());
        }
        public int checkCount = 0;
        public override void FixedUpdate()
        {
            //if (BattleSystem.instance.TurnNum >= 1 && BattleSystem.instance.EffectDelays.Count == 0 &&
            //  BattleSystem.instance.EffectDelaysAfter.Count == 0 && BattleSystem.instance.AllyTeam.Skills.Count > 10)
            //{
            //    BattleSystem.instance.AllyTeam.Skills[1].Delete();
            //}
            base.FixedUpdate();
            checkCount += 1;
            if (checkCount >= 12)
            {
                checkCount = 0;
                if (this.MainBuffCheck() && this.MainBuff.Dmg_num >= (int)(Kaguya.Info.get_stat.maxhp * 0.2f))
                {
                    BattleSystem.instance.GetBattleValue<BV_Kaguya_EX>().ChackConundrum = true;
                    base.SkillParticleOn();
                }
                else
                {
                    BattleSystem.instance.GetBattleValue<BV_Kaguya_EX>().ChackConundrum = false;
                    base.SkillParticleOff();
                }
            }
        }
        public override bool Terms()
        {
            return false;
        }
        //public void Turn1()
        //{
        //    foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
        //    {
        //        if (battleChar.Info.KeyData == "Kaguya" && !battleChar.BuffFind("B_Kaguya_S_4"))
        //        {
        //            battleChar.BuffAdd("B_Kaguya_S_4", battleChar, false, 0, false, -1, false);
        //        }
        //        if (battleChar.Info.KeyData == "Kaguya" && !battleChar.BuffFind("B_Kaguya_S_4_0"))
        //        {
        //            battleChar.BuffAdd("B_Kaguya_S_4_0", battleChar, false, 0, false, -1, false);
        //        }
        //    }
        //}
        public BattleChar Kaguya = new BattleChar();
        public B_Kaguya_S_4 MainBuff;
    }
}