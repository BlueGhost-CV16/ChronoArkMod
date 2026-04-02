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
	/// 难题「蓬莱的弹枝　-七色的弹幕-」
	/// 本阶段内，回合开始时指定一名角色，下一张使用的手牌的角色如果不是其左右的角色，其受到辉夜33%攻击力的伤害；如果是，连锁治疗其相当于辉夜16%攻击力的血量。回合结束时，如果治疗次数大于伤害次数，视为完成难题；反之，为未完成难题。
	/// </summary>
    public class S_Kaguya_5_S:Skill_Extended, IP_TurnEndButtonEnemy, IP_SkillUseHand_Team//, IP_PlayerTurn_1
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
                battleChar.MyLeftCharReturn().BuffAdd("B_Kaguya_S_5_0", battleChar);
                battleChar.MyRightCharReturn().BuffAdd("B_Kaguya_S_5_0", battleChar);
                count_Heal = 0;
                count_Hit = 0;
                Skill_count = true;
            }
        }
        public override string DescExtended(string desc)
        {
            List<string> list = new List<string>();
            foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
            {
                if (battleChar.Info.KeyData == "Kaguya")
                {
                    list.Add(((int)Misc.PerToNum(battleChar.GetStat.atk, 50f)).ToString());
                    list.Add(((int)Misc.PerToNum(battleChar.GetStat.atk, 33f)).ToString());
                }
            }
            return base.DescExtended(desc).Replace("&a", list[0]).Replace("&b", list[1]).Replace("&c", count_Heal.ToString()).Replace("&d", count_Hit.ToString());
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
                if (count_Heal > count_Hit)
                {
                    base.SkillParticleOn();
                }
                else
                {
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
        //    battleChar.MyLeftCharReturn().BuffAdd("B_Kaguya_S_5_0", battleChar);
        //    battleChar.MyRightCharReturn().BuffAdd("B_Kaguya_S_5_0", battleChar);
        //    count_Heal = 0;
        //    count_Hit = 0;
        //}
        public void SKillUseHand_Team(Skill skill)
        {
            if (!skill.Master.IsLucyNoC)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
                {
                    if (battleChar.Info.KeyData == "Kaguya")
                    {
                        foreach (BattleChar battleAlly in BattleSystem.instance.AllyTeam.AliveChars)
                        {
                            if (battleAlly.BuffFind("B_Kaguya_S_3", false))
                            {
                                //if (skill.Master == battleAlly.MyLeftCharReturn() || skill.Master == battleAlly.MyRightCharReturn())
                                if (skill.Master.BuffFind("B_Kaguya_S_5_0"))
                                {
                                    //Debug.Log("正确闪避，连锁治疗");
                                    battleAlly.Heal(battleAlly, (int)Misc.PerToNum((float)battleChar.GetStat.atk, 33f), false, false, new BattleChar.ChineHeal());
                                    count_Heal += 1;
                                }
                                else
                                {
                                    //Debug.Log("撞弹幕，受到伤害");
                                    battleAlly.Damage(battleChar, (int)Misc.PerToNum((float)battleChar.GetStat.atk, 50f), false, false, true, 0, false, false, false);
                                    count_Hit += 1;
                                }
                            }
                        }
                    }
                }
            }
            if (!skill.Master.BuffFind("B_Kaguya_S_3", false) && !skill.Master.IsLucyNoC)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
                {
                    if (battleChar.BuffFind("B_Kaguya_S_3", false))
                    {
                        battleChar.BuffRemove("B_Kaguya_S_3", true);
                    }
                    if (battleChar.BuffFind("B_Kaguya_S_5_0", false))
                    {
                        battleChar.BuffRemove("B_Kaguya_S_5_0", true);
                    }
                }
                skill.Master.BuffAdd("B_Kaguya_S_3", skill.Master, false, 0, false, -1, false);
                skill.Master.MyLeftCharReturn().BuffAdd("B_Kaguya_S_5_0", skill.Master);
                skill.Master.MyRightCharReturn().BuffAdd("B_Kaguya_S_5_0", skill.Master);
            }
        }
        public void TurnEndButtonEnemy()
        {
            if (count_Heal > count_Hit)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
                {
                    if (battleChar.Info.KeyData == "Kaguya")
                    {
                        //Debug.Log("奖励计数+1");
                        battleChar.BuffAdd("B_Kaguya_Achieve", this.BChar, false, 0, false, -1, false);
                        battleChar.SimpleTextOut(ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/Kaguya/Achieve"));
                    }
                }
            }
            else
            {
                foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
                {
                    if (battleChar.Info.KeyData == "Kaguya")
                    {
                        //Debug.Log("失败计数+1");
                        battleChar.BuffAdd("B_Kaguya_Fail", battleChar, false, 0, false, -1, false);
                        battleChar.SimpleTextOut(ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/Kaguya/Fail"));
                    }
                }
            }
            Skill_count = false;
        }
        public int count_Heal = 0;
        public int count_Hit = 0;
        public bool Skill_count = false;
    }
}