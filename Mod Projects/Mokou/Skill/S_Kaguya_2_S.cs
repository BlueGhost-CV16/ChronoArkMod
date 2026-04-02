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
	/// 难题「佛御石之钵　-不碎的意志-」
	/// 本阶段内，回合开始时指定一名角色，如果其本回合内没有使用过手中的卡牌，回合结束时获得下一回合开始时抽1回1的buff；反之，下一回合开始时随机丢弃1张手牌，法力值减少1点。
	/// </summary>
    public class S_Kaguya_2_S:Skill_Extended, IP_TurnEndButtonEnemy, IP_SkillUseHand_Team//, IP_PlayerTurn_1
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
        }
        public override void HandInit()
        {
            base.HandInit();
            this.OnePassive = true;
            if (this.MySkill.GetIsSkillinHand && !Skill_count)
            {
                BattleChar battleChar = BattleSystem.instance.AllyList.Random(this.BChar.GetRandomClass().Main);
                battleChar.BuffAdd("B_Kaguya_S_2", battleChar, false, 0, false, -1, false);
                Skill_used = false;
                Skill_count = true;
            }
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
                if (!Skill_used)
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
        //    BattleChar battleChar = BattleSystem.instance.AllyList.Random(this.BChar.GetRandomClass().Main);
        //    battleChar.BuffAdd("B_Kaguya_S_2", battleChar, false, 0, false, -1, false);
        //    Skill_used = false;
        //}
        public void SKillUseHand_Team(Skill skill)
        {
            if (skill.Master.BuffFind("B_Kaguya_S_2",false))
            {
                Skill_used = true;
            }
        }
        public void TurnEndButtonEnemy()
        {
            EX_ability_Mokou.Turn_ChackConundrum(1, BattleSystem.instance.GetBattleValue<BV_Kaguya_EX>().ChackConundrum);
            Skill_count = false;
        }
        public bool Skill_used = false;
        public bool Skill_count = false;
    }
}