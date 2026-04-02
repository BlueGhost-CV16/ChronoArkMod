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
    /// 难题「火鼠的皮衣　-不焦躁的内心-」
    /// 每回合结束时，如果最后出牌的人没有手牌，则清除所有友方的烧伤debuff；反之，再对所有友方施加2层烧伤debuff。
    /// </summary>
    public class S_Kaguya_3_S : Skill_Extended, IP_TurnEndButtonEnemy, IP_SkillUseHand_Team//, IP_PlayerTurn_1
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
                battleChar.BuffAdd("B_Kaguya_S_3", battleChar, false, 0, false, -1, false);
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
                count = 0;
                foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
                {
                    if (battleChar.BuffFind("B_Kaguya_S_3"))
                    {
                        List<Skill> list = new List<Skill>();
                        list.AddRange(this.BChar.MyTeam.Skills);
                        List<Skill> list2 = new List<Skill>();
                        for (int i = 0; i < list.Count; i++)
                        {
                            if (list[i].Master == battleChar)
                            {
                                //Debug.Log("手牌中发现目标技能");
                                list2.Add(list[i]);
                            }
                        }
                        if (list2.Count == 0)
                        {
                            //Debug.Log("手牌中没有目标技能");
                            count = 1;
                            break;
                        }
                    }
                }
                count1 = count;
                if (count1 == 1)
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
        //    battleChar.BuffAdd("B_Kaguya_S_3", battleChar, false, 0, false, -1, false);
        //}
        public void SKillUseHand_Team(Skill skill)
        {
            if (!skill.Master.BuffFind("B_Kaguya_S_3", false) && !skill.Master.IsLucyNoC)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
                {
                    if (battleChar.BuffFind("B_Kaguya_S_3", false))
                    {
                        battleChar.BuffRemove("B_Kaguya_S_3", true);
                    }
                }
                skill.Master.BuffAdd("B_Kaguya_S_3", this.BChar, false, 0, false, -1, false);
            }
        }
        public void TurnEndButtonEnemy()
        {
            EX_ability_Mokou.Turn_ChackConundrum(2, BattleSystem.instance.GetBattleValue<BV_Kaguya_EX>().ChackConundrum);
            Skill_count = false;
        }
        public int count = 0;
        public int count1 = 0;
        public bool Skill_count = false;
    }
}