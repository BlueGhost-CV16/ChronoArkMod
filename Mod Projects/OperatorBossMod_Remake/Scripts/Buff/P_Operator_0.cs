using System;
using System.Collections;
using System.Collections.Generic;
using ChronoArkMod;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

namespace OperatorBossMod_Remake
{
    public class P_Operator_0 : Buff, IP_SkillUseHand_Team, IP_PlayerTurn, IP_BuffAddAfter
    {
        public void BE_Check()
        {
            if (BE != null)
            {
                if (MyBEAni == null)
                {
                    MyBEAni = this.BE?.GetComponent<Animator>();
                }
                if (MyBuff == null)
                {
                    MyBuff = this.MyChar.GetBattleChar?.BuffReturn("B_Operator_P_0_Boss");
                    nownum = 0;
                }
                if (AllyBuff == null)
                {
                    foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                    {
                        if (battleChar.BuffFind("B_Operator_P_0_Hint"))
                        {
                            AllyBuff = battleChar.BuffReturn("B_Operator_P_0_Hint");
                            break;
                        }
                    }
                }
                if (MyBuff != null)
                {
                    nownum = MyBuff.StackNum % 6;
                    if (MyBuff.StackNum == 6)
                    {
                        MyBuff = null;
                    }
                }
                //if (nownum != lastnum)
                //{
                    //lastnum = nownum;
                    MyBEAni?.SetInteger("Stack", nownum);
                //}
            }
        }
        public bool AllyBuff_Check()
        {
            if (AllyBuff == null)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                {
                    if (battleChar.BuffFind("B_Operator_P_0_Hint"))
                    {
                        AllyBuff = battleChar.BuffReturn("B_Operator_P_0_Hint");
                        break;
                    }
                }
            }
            return AllyBuff != null;
        }
        //public void BE_Clear()
        //{
        //    MyBuff = null;
        //    MyBEAni = null;
        //    AllyBuff = null;
        //    //nownum = 0;
        //}
        public override void Init()
        {
            base.Init();
            this.BE_Check();
            (this.MyChar.GetBattleChar as BattleEnemy).ChangeSprite(ModManager.getModInfo("OperatorBossMod_Remake").
              assetInfo.GetAssetBundle("operator_bossmod-modtheark.asset").
              LoadAsset<GameObject>("Assets/Operator_BossMod-ModtheArk/MainBoss_Battle/MainBoss_Battle.prefab"));
            //UnityEngine.Debug.Log("atk" + this.MyChar.GetBattleChar.GetStat.atk);
            //UnityEngine.Debug.Log("def" + this.MyChar.GetBattleChar.GetStat.def);
            //UnityEngine.Debug.Log("cri" + this.MyChar.GetBattleChar.GetStat.cri);
            //UnityEngine.Debug.Log("dod" + this.MyChar.GetBattleChar.GetStat.dod);
            //UnityEngine.Debug.Log("hit" + this.MyChar.GetBattleChar.GetStat.hit);
            //UnityEngine.Debug.Log("RES_CC" + this.MyChar.GetBattleChar.GetStat.RES_CC);
            //UnityEngine.Debug.Log("RES_DEBUFF" + this.MyChar.GetBattleChar.GetStat.RES_DEBUFF);
            //UnityEngine.Debug.Log("RES_DOT" + this.MyChar.GetBattleChar.GetStat.RES_DOT);
            //nownum = -1;
            //lastnum = -1;
        }
        public override void BuffStat()
        {
            base.BuffStat();
            this.BE_Check();
        }
        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            if (BuffTaker == this.MyChar.GetBattleChar && addedbuff.BuffData.Key == "B_Operator_P_0_Boss")
            {
                this.BE_Check();
            }
        }
        public void SKillUseHand_Team(Skill skill)
        {
            //if (skill.Master.Info.Ally && !skill.Master.IsLucyNoC && !skill.Master.BuffFind("B_Operator_P_0_Hint"))
            //{
            //    foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            //    {
            //        if (battleChar.BuffFind("B_Operator_P_0_Hint"))
            //        {
            //            return;
            //        }
            //    }
            //    skill.Master.BuffAdd("B_Operator_P_0_Hint", this.MyChar.GetBattleChar);
            //}
            if (skill.Master.Info.Ally && !skill.Master.IsLucyNoC && skill.UsedApNum != 0)
            {
                if (AllyBuff_Check())
                {
                    if (skill.Master == AllyBuff.MyChar.GetBattleChar)
                    {
                        this.MyChar.GetBattleChar.BuffAdd("B_Operator_P_0_Boss", this.MyChar.GetBattleChar);
                        //this.BE_Check();
                        return;
                    }
                    else
                    {
                        AllyBuff.SelfDestroy();
                    }
                }
                AllyBuff = skill.Master.BuffAdd("B_Operator_P_0_Hint", this.MyChar.GetBattleChar);

                //if (AllyBuff_Check() && skill.Master == AllyBuff.MyChar.GetBattleChar)
                //{
                //    this.MyChar.GetBattleChar.BuffAdd("B_Operator_P_0_Boss", this.MyChar.GetBattleChar);
                //    this.BE_Check();
                //}
                //else
                //{
                //    if (AllyBuff_Check())
                //    {
                //        AllyBuff.SelfDestroy();
                //    }
                //    AllyBuff = skill.Master.BuffAdd("B_Operator_P_0_Hint", this.MyChar.GetBattleChar);
                //}
                
                //for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
                //{
                //    if (BattleSystem.instance.AllyTeam.AliveChars[i].Info == skill.Master.Info && BattleSystem.instance.AllyTeam.AliveChars[i].BuffFind("B_Operator_P_0_Hint", false))
                //    {
                //        this.MyChar.GetBattleChar.BuffAdd("B_Operator_P_0_Boss", this.MyChar.GetBattleChar);
                //    }
                //    BattleSystem.instance.AllyTeam.AliveChars[i].BuffRemove("B_Operator_P_0_Hint", false);
                //}
            }
        }
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //}
        Buff MyBuff;
        Buff AllyBuff;
        Animator MyBEAni;
        int nownum;
        //int lastnum;
        public void Turn()
        {
            this.MyChar.GetBattleChar.BuffAdd("B_Operator_P_0_Boss", this.BChar);
        }
    }
    public class B_Operator_P_0_Hint : Buff, IP_SkillUse_Team, IP_SkillUse_BasicSkill, IP_WaitButton, IP_PlayerTurn_1
    {
        public void Buff_Check()
        {
            foreach (Skill skill0 in BattleSystem.instance.AllyTeam.Skills)
            {
                if (skill0.Master == this.MyChar.GetBattleChar && skill0.AP == 0)
                {
                    if (skill0.MyButton != null)
                    {
                        BuffObject buffObject1 = null;
                        foreach (BuffObject buffObject in skill0.MyButton.SkillBuffList)
                        {
                            if (this == buffObject.MyBuff)
                            {
                                buffObject1 = buffObject;
                                break;
                            }
                        }
                        if (buffObject1 != null)
                        {
                            skill0.MyButton.SkillBuffList.Remove(buffObject1);
                            UnityEngine.Object.Destroy(buffObject1.gameObject);
                        }
                    }
                }
            }
        }
        public void SkillUseTeam(Skill skill)
        {
            this.Buff_Check();
        }
        public void SkillUseBasicSkill(Skill skill)
        {
            this.Buff_Check();
        }
        public void UseWaitButton()
        {
            this.Buff_Check();
        }
        public void Turn1()
        {
            this.Buff_Check();
        }
        public override bool UseSkillBuff(Skill MySkill)
        {
            if (MySkill.AP == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
    public class B_Operator_P_0_Boss : Buff
    {
        public override void Init()
        {
            if (base.StackNum >= 6)
            {
                BattleSystem.DelayInput(this.BuffAdd());
            }
        }
        private IEnumerator BuffAdd()
        {
            BattleSystem.DelayInput(OperatorText.Stack6(this.BChar));
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                battleChar.BuffAdd("B_Operator_P_0_Control", this.BChar, PlusTagPer: 999);
                MasterAudio.PlaySound("Operator_BossMod-ModtheArk\\operator_bossmod-modtheark.asset:6Stack", 1f, null, 0f, null, null, false, false);
            }
            if (this.BChar.BuffFind("P_Operator_2") &&
              BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == "Operator_Phase3Ex_Outside") == null)
            {
                Debug.Log("准备生成狩猎系统");
                BattleSystem.instance.CreatEnemy("Operator_Phase3Ex_Outside", new Vector3(8f, 0f, 3f), true);
            }
            SelfDestroy();
            yield return new WaitForFixedUpdate();
        }
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusStat.def = (float)(10 * base.StackNum);
        }
    }
    public class B_Operator_P_0_Control : Buff, IP_WaitButton
    {
        public override void Init()
        {
            this.PlusStat.Stun = true;
            max_num = BattleSystem.instance.AllyTeam.LucyChar.BuffFind("B_Operator_Turbulence_2") ? 3 : 2;
            num = BattleSystem.instance.AllyTeam.LucyChar.BuffFind("B_Operator_Turbulence_2") ? 3 : 2;
        }
        int max_num = 2;
        int num = 2;
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", max_num.ToString()).Replace("&b", num.ToString());
        }
        public void UseWaitButton()
        {
            num -= 1;
            if (num <= 0)
            {
                this.SelfDestroy();
            }
        }
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    this.BE?.gameObject.SetActive(true);
        //}
    }
}

