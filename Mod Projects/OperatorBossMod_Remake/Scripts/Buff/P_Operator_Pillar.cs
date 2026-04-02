using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using I2.Loc;
using BasicMethods;
using static Mono.Security.X509.X520;
using Spine;
using ChronoArkMod;

namespace OperatorBossMod_Remake
{
    public class P_Operator_Pillar_main : OperatorBaseBuff, IP_EnemyNewTurn, IP_PlayerTurn_1, IP_HPChange, IP_BattleStart_UIOnBefore, IP_BattleStart_Ones, IP_EnemyAttackScene
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.invincibility = true;
            this.PlusStat.Vanish = this.PlusStat.invincibility;
            if (this.BE != null)
            {
                this.BE.gameObject.SetActive(true);
                this.BE.transform.localScale = new Vector3(1.75f, 1.75f, 1.75f);
            }
        }
        //public override void BuffStat()
        //{
        //    base.BuffStat();
        //    //if (BattleSystem.instance != null)
        //    //{
        //    //    if (BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Count <= 1||this.MyChar.GetBattleChar.HP <= this.MyChar.GetBattleChar.GetStat.maxhp * 0.9f)
        //    //    {
        //    //        this.PlusStat.Vanish = false;
        //    //    }
        //    //    else
        //    //    {
        //    //        
        //    //        this.PlusStat.Vanish = this.PlusStat.invincibility;
        //    //    }
        //    //}
        //    //else
        //    //{
        //    //    this.PlusStat.Vanish = false; 
        //    //}
        //}
        public void BattleStartUIOnBefore(BattleSystem Ins)
        {
            MasterAudio.PlaySound("BGM_OperatorBoss");
        }
        private bool DeathLayer = false;
        private bool InnerSpace = false;
        private int FinalControl = 0;
        public IEnumerator EnemyAttackScene(Skill UseSkill, List<BattleChar> Targets)
        {
            if (!this.DeathLayer && UseSkill.MySkill.KeyID == "S_Operator_Phase1_0")
            {
                this.DeathLayer = true;
                yield return OperatorText.DeathLayer(this.MyChar.GetBattleChar);
            }
            if (!this.InnerSpace && UseSkill.MySkill.KeyID == "S_Operator_Phase3")
            {
                this.InnerSpace = true;
                yield return OperatorText.InnerSpace(this.MyChar.GetBattleChar);
            }
            if (this.FinalControl < 4 && UseSkill.MySkill.KeyID == "S_Operator_FinalControl")
            {
                yield return OperatorText.FinalControl(this.MyChar.GetBattleChar, this.FinalControl);
                this.FinalControl++;
            }
            yield break;
        }
        public void BattleStart(BattleSystem Ins)
        {
            this.Turbulence_SkillList.Clear();
            BattleSystem.DelayInput(OperatorText.BattleStartText(this.MyChar.GetBattleChar));
        }
        public void HPChange(BattleChar Char, bool Healed)
        {
            if (this.MyChar.GetBattleChar.HP < this.MyChar.GetBattleChar.GetStat.maxhp / 2 && !HalfHP)
            {
                this.PlusStat.invincibility = true;
                HalfHP = true;
                this.MyChar.GetBattleChar.HP = this.MyChar.GetBattleChar.GetStat.maxhp / 2;
                MainAI.Phase = 6;
                this.BE.gameObject.SetActive(true);
            }
        }
        bool HalfHPAfter = false;
        bool HalfHP = false;
        bool Phase2 = false;
        bool Phase5 = false;
        public void EnemyNewTurn()
        {
            this.MainAI.PhaseTurn += 1;
        }
        public void Turn1()
        {
            if (BattleSystem.instance.TurnNum == 1)
            {
                this.Turbulence_Create();
            }
            else if (BattleSystem.instance.TurnNum % 4 == 0 && BattleSystem.instance.TurnNum <= 25)
            {
                this.Turbulence_Choose();
            }
            //第二阶段回合开始时，获得入侵核心露西技能。
            if (MainAI.Phase >= 2 && !Phase2)
            {
                Skill skill1 = Skill.TempSkill("S_Operator_Lucy_TimeCore_0", BattleSystem.instance.AllyTeam.LucyAlly, BattleSystem.instance.AllyTeam);
                skill1.Master = BattleSystem.instance.AllyTeam.LucyAlly;
                BattleSystem.instance.AllyTeam.Add(skill1, true);
                Phase2 = true;
            }
            //第五阶段回合开始时，获得入侵核心露西技能。
            else if (MainAI.Phase >= 5 && !Phase5)
            {
                //Skill skill1 = Skill.TempSkill("S_Operator_Lucy_1", BattleSystem.instance.AllyTeam.LucyAlly, BattleSystem.instance.AllyTeam);
                Skill skill1 = Skill.TempSkill("S_Operator_Lucy_TimeCore_1", BattleSystem.instance.AllyTeam.LucyAlly, BattleSystem.instance.AllyTeam);
                skill1.Master = BattleSystem.instance.AllyTeam.LucyAlly;
                BattleSystem.instance.AllyTeam.Add(skill1, true);
                Phase5 = true;
            }
            //第五阶段50%时锁定生命直到下个回合开始。变更下一轮行动为时空暂停。
            if (HalfHP && !HalfHPAfter)
            {
                HalfHPAfter = true;
                this.PlusStat.invincibility = false;
                if (BattleSystem.instance.AllyTeam.AliveChars.Count != 0)
                {
                    BattleSystem.instance.AllyTeam.WaitCount += 10;
                    BattleSystem.DelayInput(BattleSystem.instance.ForceAction(this.BChar.Skills[8],
                      BattleSystem.instance.AllyTeam.AliveChars.Random(this.BChar.GetRandomClass().Target), false, false, true));
                    //List<BattleChar> list = new List<BattleChar>();
                    //Skill skill = Skill.TempSkill("S_Operator_Phase1_0_Double", this.BChar, this.BChar.MyTeam);
                    //list.AddRange((this.BChar as BattleEnemy).Ai.TargetSelect(skill));
                    //BattleSystem.instance.EnemyCastEnqueue(this.BChar as BattleEnemy, skill, list, BattleSystem.instance.AllyTeam.TurnActionNum + 9);
                    BattleSystem.DelayInput(OperatorText.TimePause(this.BChar));
                    this.BE.gameObject.SetActive(false);
                    //MainAI.Phase = 5;
                }
            }
            //露西技能杀毒于战斗开始时拿到手中，使用完会跟随洗牌返回牌库。
            if (BattleSystem.instance.TurnNum == 1)
            {
                Skill skill0 = Skill.TempSkill("S_Operator_Lucy_0", BattleSystem.instance.AllyTeam.LucyAlly, BattleSystem.instance.AllyTeam);
                skill0.Master = BattleSystem.instance.AllyTeam.LucyAlly;
                BattleSystem.instance.AllyTeam.Add(skill0, true);
            }
            //被动：时间模块（黑雾到来回合获得）
            //每回合开始，操纵者对一个未拥有时间停止状态的角色释放时间停止。
            if (BattleSystem.instance.TurnNum >= BattleSystem.instance.FogTurn)
            {
                if (!this.MyChar.GetBattleChar.BuffFind("P_Operator_3"))
                {
                    this.MyChar.GetBattleChar.BuffAdd("P_Operator_3", this.MyChar.GetBattleChar);
                }
            }
        }
        //IEnumerator Phase6()
        //{
        //    yield return BattleSystem.instance.ForceAction(this.BChar.Skills[8], 
        //      BattleSystem.instance.AllyTeam.AliveChars.Random(this.BChar.GetRandomClass().Target), false, false, true);
        //    yield return OperatorText.TimePause(this.BChar);
        //    //MainAI.Phase = 5;
        //    yield break;
        //}
        public void Turbulence_Create()
        {
            BattleChar Lucy = BattleSystem.instance.AllyTeam.LucyChar;
            foreach (string name in Turbulence_List)
            {
                Skill skill = Skill.TempSkill(name, Lucy, Lucy.MyTeam);
                Turbulence_SkillList.Add(skill);
            }
            Skill skill1 = Skill.TempSkill("S_Operator_Turbulence_Ex", Lucy, Lucy.MyTeam);
            Turbulence_SkillList_Hidden.Add(skill1);
            BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect
              (Turbulence_SkillList, new SkillButton.SkillClickDel(this.SkillSelect),
              ModManager.getModInfo("OperatorBossMod_Remake").localizationInfo.SystemLocalizationUpdate("BattleDia/Turbulence_Create"), true, false));
        }
        public void SkillSelect(SkillButton Mybutton)
        {
        }
        public void Turbulence_Choose()
        {
            if (Turbulence_SkillList.Count > 0)
            {
                BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect
                  (Turbulence_SkillList, new SkillButton.SkillClickDel(this.Turbulence_Effect), 
                  ModManager.getModInfo("OperatorBossMod_Remake").localizationInfo.SystemLocalizationUpdate("BattleDia/Turbulence_Choose"), false, false));
            }
            else if (MainAI.Phase >= 5)
            {
                BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect
                  (Turbulence_SkillList_Hidden, new SkillButton.SkillClickDel(this.Turbulence_LucyWin),
                  ModManager.getModInfo("OperatorBossMod_Remake").localizationInfo.SystemLocalizationUpdate("BattleDia/Turbulence_Choose"), false, false));
            }
        }
        private void Turbulence_Effect(SkillButton Mybutton)
        {
            Turbulence_SkillList.Remove(Mybutton.Myskill);
            switch (Mybutton.Myskill.MySkill.KeyID)
            {
                case "S_Operator_Turbulence_0":
                    foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                    {
                        if (battleChar.HP < battleChar.GetStat.maxhp)
                        {
                            int num = battleChar.GetStat.maxhp - battleChar.HP;
                            battleChar.Heal(battleChar, (float)num, false, true);
                        }
                    }
                    foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars_Vanish)
                    {
                        if (battleChar.HP < battleChar.GetStat.maxhp)
                        {
                            int num = battleChar.GetStat.maxhp - battleChar.HP;
                            battleChar.Heal(battleChar, (float)num, false, true);
                        }
                    }
                    foreach (Skill skill in BasicMethods.BV_ExceptDeck.TryGetExcptedSkills())
                    {
                        if (skill.Disposable && !skill.isExcept && !skill.Master.IsLucyNoC)
                        {
                            BattleSystem.instance.AllyTeam.Skills_Deck.Add(skill);
                            BasicMethods.BV_ExceptDeck.RemoveSkill(skill);
                        }
                    }
                    BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, true));
                    break;
                case "S_Operator_Turbulence_1":
                    BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_Operator_Turbulence_1", BattleSystem.instance.AllyTeam.LucyChar);
                    foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                    {
                        battleChar.BuffAdd("B_Operator_Turbulence_1_0", battleChar);
                    }
                    foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars_Vanish)
                    {
                        battleChar.BuffAdd("B_Operator_Turbulence_1_0", battleChar);
                    }
                    break;
                case "S_Operator_Turbulence_2":
                    CustomMethods.GetEquip();
                    CustomMethods.GetEquip();
                    CustomMethods.GetEquip();
                    BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_Operator_Turbulence_2", BattleSystem.instance.AllyTeam.LucyChar);
                    break;
                case "S_Operator_Turbulence_3":
                    BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_Operator_Turbulence_3", BattleSystem.instance.AllyTeam.LucyChar);
                    break;
                case "S_Operator_Turbulence_4":
                    BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_Operator_Turbulence_4", BattleSystem.instance.AllyTeam.LucyChar);
                    foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars_Vanish)
                    {
                        battleChar.BuffAdd("B_Operator_Turbulence_4_0", battleChar);
                    }
                    break;
            }
        }
        private void Turbulence_LucyWin(SkillButton Mybutton)
        {
            BattleSystem.DelayInput(OperatorText.LucyWin(MyBoss));
            foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars_Vanish)
            {
                if (battleChar.Info.KeyData == "Operator_Phase3Ex_Inside" || battleChar.Info.KeyData == "Operator_Phase3Ex_Outside" || battleChar.Info.KeyData == "Operator_TimeCore")
                {
                    battleChar.Dead();
                }
            }
            this.BChar.Dead();
            //foreach (BattleEnemy battleEnemy in Boss_and_Pillars)
            //{
            //    if (!battleEnemy?.IsDead ?? false)
            //    {
            //        battleEnemy.Dead();
            //    }
            //}
        }
        public List<Skill> Turbulence_SkillList = new List<Skill>();
        public List<Skill> Turbulence_SkillList_Hidden = new List<Skill>();
        private readonly List<string> Turbulence_List = new List<string>()
        {
            "S_Operator_Turbulence_0", "S_Operator_Turbulence_1",
            "S_Operator_Turbulence_2", "S_Operator_Turbulence_3",
            "S_Operator_Turbulence_4"
        };
        private readonly List<string> Skilllist = new List<string>()
        {
            "S_Operator_Phase1_0", "S_Operator_Phase1_0_Double",
            "S_Operator_TimeCore_0"
        };
        //调整死亡射线的技能特效
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            foreach(SkillParticle skillParticle in BattleSystem.instance.Particles)
            {
                if (Skilllist.Contains(skillParticle?.SkillData?.MySkill.KeyID))
                {
                    float angle = 0;
                    if (skillParticle.TargetChar.Count >= 1)
                    {
                        if (skillParticle.TargetChar[0].transform.parent.childCount >= 0)
                        {
                            int posi = -1;
                            float min = 999;
                            for (int i = 0; i < skillParticle.TargetChar[0].transform.parent.childCount; i++)
                            {
                                float distance = (skillParticle.TargetChar[0].transform.parent.GetChild(i).position - skillParticle.transform.position).magnitude;
                                if (distance < min)
                                {
                                    posi = i;
                                    min = distance;
                                }
                            }
                            switch (posi)
                            {
                                case 0:
                                    angle = -45;
                                    break;
                                case 1:
                                    angle = -15;
                                    break;
                                case 2:
                                    angle = 15;
                                    break;
                                case 3:
                                    angle = 45;
                                    break;

                            }
                        }
                        skillParticle.transform.rotation = Quaternion.Euler(0, 0, angle - 90);
                    }
                }
            }
            //if (Beatable && !HalfHP)
            //{
            //    this.PlusStat.invincibility = false;
            //}
            //else
            //{
            //    this.PlusStat.invincibility = true;
            //}
            //if (this.BE != null)
            //{
            //    if (this.PlusStat.invincibility)
            //    {
            //        this.BE.gameObject.SetActive(true);
            //        this.BE.transform.localScale = new Vector3(1.75f, 1.75f, 1.75f);
            //    }
            //    else
            //    {
            //        this.BE.gameObject.SetActive(false);
            //    }
            //}
            //if (MainAI.Phase >= 2)
            //{
            //    if (!this.MyChar.GetBattleChar.BuffFind("P_Operator_1"))
            //    {
            //        this.MyChar.GetBattleChar.BuffAdd("P_Operator_1", this.MyChar.GetBattleChar);
            //    }
            //    if (!this.MyChar.GetBattleChar.BuffFind("B_Operator_P_1_Alpha_Boss"))
            //    {
            //        this.MyChar.GetBattleChar.BuffAdd("B_Operator_P_1_Alpha_Boss", this.MyChar.GetBattleChar);
            //        BattleSystem.DelayInput(OperatorText.Alpha(this.MyChar.GetBattleChar));
            //    }
            //}
            //if (MainAI.Phase >= 3)
            //{
            //    if (!this.MyChar.GetBattleChar.BuffFind("B_Operator_P_1_Beta_Boss"))
            //    {
            //        this.MyChar.GetBattleChar.BuffAdd("B_Operator_P_1_Beta_Boss", this.MyChar.GetBattleChar);
            //        BattleSystem.DelayInput(OperatorText.Beta(this.MyChar.GetBattleChar));
            //    }
            //}
            //if (MainAI.Phase >= 4)
            //{
            //    if (!this.MyChar.GetBattleChar.BuffFind("B_Operator_P_1_Gamma_Boss"))
            //    {
            //        this.MyChar.GetBattleChar.BuffAdd("B_Operator_P_1_Gamma_Boss", this.MyChar.GetBattleChar);
            //        BattleSystem.DelayInput(OperatorText.Gamma(this.MyChar.GetBattleChar));
            //    }
            //}
            //if (MainAI.Phase >= 5)
            //{
            //    if (!this.MyChar.GetBattleChar.BuffFind("P_Operator_2"))
            //    {
            //        this.MyChar.GetBattleChar.BuffAdd("P_Operator_2", this.MyChar.GetBattleChar);
            //    }
            //}
            //if (BattleSystem.instance.TurnNum >= BattleSystem.instance.FogTurn)
            //{
            //    if (!this.MyChar.GetBattleChar.BuffFind("P_Operator_3"))
            //    {
            //        this.MyChar.GetBattleChar.BuffAdd("P_Operator_3", this.MyChar.GetBattleChar);
            //    }
            //}
        }
    }
    public class P_Operator_Pillar_0 : OperatorBaseBuff, IP_Dead, IP_TurnEnd
    {
        public override void Init()
        {
            base.Init();
        }
        //死亡时将下一个病毒显现，进入下一个阶段
        public void Dead()
        {
            MainAI.PhaseChange(2);
            MyBoss.BuffAdd("P_Operator_1", MyBoss);
            BattleSystem.DelayInput(OperatorText.PainDMG(this.MyChar.GetBattleChar));
            MyBoss.BuffAdd("B_Operator_P_1_Alpha_Boss", MyBoss);
            if (this.Pillar_1.BuffFind("P_Operator_Pillar_1", true))
            {
                this.Pillar_1.BuffReturn("P_Operator_Pillar_1").PlusStat.invincibility = false;
                this.Pillar_1.BuffReturn("P_Operator_Pillar_1").PlusStat.Vanish = false;
            }
            //BattleSystem.DelayInput(OperatorText.Alpha(MyBoss));
        }
        //回合结束时自身受到每回合痛苦伤害的伤害。
        public void TurnEnd()
        {
            int num = 0;
            foreach (Buff buff in this.MyChar.GetBattleChar.Buffs)
            {
                num += buff.DotDMGView();
            }
            if (num > 0)
            {
                this.MyChar.GetBattleChar.Damage(BattleSystem.instance.DummyChar, num, false, true);
            }
        }
    }
    public class P_Operator_Pillar_1 : OperatorBaseBuff, IP_Dead, IP_TurnEnd//, IP_SomeOneDead
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.invincibility = !Pillar_0?.IsDead ?? false;
            this.PlusStat.Vanish = this.PlusStat.invincibility;
        }
        //死亡时将下一个病毒显现，进入下一个阶段
        public void Dead()
        {
            MainAI.PhaseChange(3);
            MyBoss.BuffAdd("B_Operator_P_1_Beta_Boss", MyBoss);
            if (this.Pillar_2.BuffFind("P_Operator_Pillar_2", true))
            {
                this.Pillar_2.BuffReturn("P_Operator_Pillar_2").PlusStat.invincibility = false;
                this.Pillar_2.BuffReturn("P_Operator_Pillar_2").PlusStat.Vanish = false;
            }
            //BattleSystem.DelayInput(OperatorText.Beta(MyBoss));
        }
        //上一个柱子死后解除无敌与不可指向
        //public void SomeOneDead(BattleChar DeadChar)
        //{
        //    this.PlusStat.invincibility = !Pillar_0?.IsDead ?? false;
        //    this.PlusStat.Vanish = this.PlusStat.invincibility;
        //}
        //回合结束时自身受到每回合痛苦伤害的伤害。
        public void TurnEnd()
        {
            int num = 0;
            foreach (Buff buff in this.MyChar.GetBattleChar.Buffs)
            {
                num += buff.DotDMGView();
            }
            if (num > 0)
            {
                this.MyChar.GetBattleChar.Damage(BattleSystem.instance.DummyChar, num, false, true);
            }
        }
    }
    public class P_Operator_Pillar_2 : OperatorBaseBuff, IP_Dead, IP_TurnEnd//, IP_SomeOneDead
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.invincibility = !Pillar_1?.IsDead ?? false;
            this.PlusStat.Vanish = this.PlusStat.invincibility;
        }
        //死亡时将下一个病毒显现，进入下一个阶段
        public void Dead()
        {
            MainAI.PhaseChange(4);
            MyBoss.BuffAdd("B_Operator_P_1_Gamma_Boss", MyBoss);
            if (this.Pillar_3.BuffFind("P_Operator_Pillar_3", true))
            {
                this.Pillar_3.BuffReturn("P_Operator_Pillar_3").PlusStat.invincibility = false;
                this.Pillar_3.BuffReturn("P_Operator_Pillar_3").PlusStat.Vanish = false;
            }
            //BattleSystem.DelayInput(OperatorText.Gamma(MyBoss));
        }
        //上一个柱子死后解除无敌与不可指向
        //public void SomeOneDead(BattleChar DeadChar)
        //{
        //    this.PlusStat.invincibility = !Pillar_1?.IsDead ?? false;
        //    this.PlusStat.Vanish = this.PlusStat.invincibility;
        //}
        //回合结束时自身受到每回合痛苦伤害的伤害。
        public void TurnEnd()
        {
            int num = 0;
            foreach (Buff buff in this.MyChar.GetBattleChar.Buffs)
            {
                num += buff.DotDMGView();
            }
            if (num > 0)
            {
                this.MyChar.GetBattleChar.Damage(BattleSystem.instance.DummyChar, num, false, true);
            }
        }
    }
    public class P_Operator_Pillar_3 : OperatorBaseBuff, IP_Dead, IP_TurnEnd//, IP_SomeOneDead
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.invincibility = !Pillar_2?.IsDead ?? false;
            this.PlusStat.Vanish = this.PlusStat.invincibility;
        }
        //死亡时将下一个病毒显现，进入下一个阶段
        public void Dead()
        {
            MainAI.PhaseChange(5);
            MyBoss.BuffAdd("P_Operator_2", MyBoss);
            if (MyBoss.BuffFind("P_Operator_Pillar_main", true))
            {
                MyBoss.BuffReturn("P_Operator_Pillar_main").PlusStat.invincibility = false;
                MyBoss.BuffReturn("P_Operator_Pillar_main").PlusStat.Vanish = false;
                MyBoss.BuffReturn("P_Operator_Pillar_main").BE?.gameObject.SetActive(false);
            }
        }
        //上一个柱子死后解除无敌与不可指向
        //public void SomeOneDead(BattleChar DeadChar)
        //{
        //    this.PlusStat.invincibility = !Pillar_2?.IsDead ?? false;
        //    this.PlusStat.Vanish = this.PlusStat.invincibility;
        //}
        //回合结束时自身受到每回合痛苦伤害的伤害。
        public void TurnEnd()
        {
            int num = 0;
            foreach (Buff buff in this.MyChar.GetBattleChar.Buffs)
            {
                num += buff.DotDMGView();
            }
            if (num > 0)
            {
                this.MyChar.GetBattleChar.Damage(BattleSystem.instance.DummyChar, num, false, true);
            }
        }
    }
}

