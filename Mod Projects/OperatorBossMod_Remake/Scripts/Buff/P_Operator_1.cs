using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using DG.Tweening;
using BasicMethods;
using Spine;
namespace OperatorBossMod_Remake
{
    public class P_Operator_1 : Buff, IP_PlayerTurn, IP_TurnEnd, IP_SkillUseHand_Team, IP_Draw, IP_OnSkillLeaveHand
    {
        public void Char_Clear()
        {
            AlphaChar = null;
            BetaChar = null;
            GammaChar = null;
            GammaDict = new Dictionary<BattleChar, int>();
            //foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars_Vanish)
            //{
            //    battleChar.BuffRemove("B_Operator_P_1_Alpha_Ally", true);
            //    battleChar.BuffRemove("B_Operator_P_1_Beta_Ally", true);
            //    battleChar.BuffRemove("B_Operator_P_1_Gamma_Ally", true);
            //}
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            //this.Char_Clear();
        }
        public void Char_Check()
        {
            if (!this.MyChar.GetBattleChar.BuffFind("B_Operator_P_1_Beta_Boss"))
            {
                return;
            }
            List<Skill> skills = BattleSystem.instance.AllyTeam.Skills;
            //BetaChar = null;
            for (int i = skills.Count - 1; i >= 0; i--)
            {
                if (skills[i].Master.Info.Ally && !skills[i].Master.IsLucyNoC)
                {
                    if (BetaChar == null)
                    {
                        skills[i].Master.BuffAdd("B_Operator_P_1_Beta_Ally", this.MyChar.GetBattleChar);
                        BetaChar = skills[i].Master;
                    }
                    else if (skills[i].Master != BetaChar)
                    {
                        BetaChar.BuffRemove("B_Operator_P_1_Beta_Ally", true);
                        skills[i].Master.BuffAdd("B_Operator_P_1_Beta_Ally", this.MyChar.GetBattleChar);
                        BetaChar = skills[i].Master;
                    }
                    return;
                }
            }
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars_Vanish)
            {
                battleChar.BuffRemove("B_Operator_P_1_Beta_Ally", true);
            }
            BetaChar = null;
        }
        public IEnumerator Draw(Skill Drawskill, bool NotDraw)
        {
            this.Char_Check();
            yield break;
        }
        public bool OnSkillLeaveHand(Skill skill, bool isUsed)
        {
            this.Char_Check();
            return true;
        }
        public void SKillUseHand_Team(Skill skill)
        {
            BattleSystem.DelayInputAfter(this._Char_Check(skill));
        }
        private IEnumerator _Char_Check(Skill skill)
        {
            this.Char_Check();
            if (!this.MyChar.GetBattleChar.BuffFind("B_Operator_P_1_Alpha_Boss"))
            {
                yield break;
            }
            if (skill.Master.Info.Ally && !skill.Master.IsLucyNoC)
            {
                if (skill.IsDamage)
                {
                    if (AlphaChar != null)
                    {
                        if (skill.Master != AlphaChar)
                        {
                            AlphaChar.BuffRemove("B_Operator_P_1_Alpha_Ally", true);
                            skill.Master.BuffAdd("B_Operator_P_1_Alpha_Ally", this.MyChar.GetBattleChar);
                            AlphaChar = skill.Master;
                        }
                    }
                    else
                    {
                        AlphaChar = skill.Master;
                        skill.Master.BuffAdd("B_Operator_P_1_Alpha_Ally", this.MyChar.GetBattleChar);
                    }
                }
                if (!this.MyChar.GetBattleChar.BuffFind("B_Operator_P_1_Gamma_Boss"))
                {
                    yield break;
                }
                GammaDict[skill.Master] = GammaDict.ContainsKey(skill.Master) ? GammaDict[skill.Master] + 1 : 1;
                if (GammaChar != null)
                {
                    if (GammaDict[skill.Master] > GammaDict[GammaChar])
                    {
                        GammaChar.BuffRemove("B_Operator_P_1_Gamma_Ally", true);
                        skill.Master.BuffAdd("B_Operator_P_1_Gamma_Ally", this.MyChar.GetBattleChar);
                        GammaChar = skill.Master;
                    }
                }
                else
                {
                    GammaChar = skill.Master;
                    skill.Master.BuffAdd("B_Operator_P_1_Gamma_Ally", this.MyChar.GetBattleChar);
                }
            }
            yield return new WaitForFixedUpdate();
        }
        public BattleChar AlphaChar;
        public BattleChar BetaChar;
        public BattleChar GammaChar;
        public Dictionary<BattleChar, int> GammaDict;
        public void Turn()
        {
            this.Char_Clear();
            foreach (IP_PlayerTurn_Operator ip in BasicMethods.CustomMethods.GetAll_IP_InBattle<IP_PlayerTurn_Operator>())
            {
                ip?.PlayerTurn_Operator();
            }
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                DealDamage(battleChar);
            }
        }
        public void TurnEnd()
        {
            foreach (IP_TurnEnd_Operator ip in BasicMethods.CustomMethods.GetAll_IP_InBattle<IP_TurnEnd_Operator>())
            {
                ip?.TurnEnd_Operator();
            }
        }
        //bool hasPainDMGed = false;
        public void DealDamage(BattleChar battleChar)
        {
            int num = 0;
            int baseDamage = 3;
            if (battleChar.BuffFind("B_Operator_P_1_Alpha"))
            {
                num += 1;
            }
            if (battleChar.BuffFind("B_Operator_P_1_Beta"))
            {
                num += 1;
            }
            if (battleChar.BuffFind("B_Operator_P_1_Gamma"))
            {
                num += 1;
            }
            if (BattleSystem.instance.AllyTeam.LucyChar.BuffFind("B_Operator_Turbulence_1"))
            {
                baseDamage += 1;
            }
            //if (num != 0 && !hasPainDMGed)
            //{
            //    hasPainDMGed = true;
            //}
            /*
            switch (num)
            {
                case 1:
                    battleChar.Damage(this.MyChar.GetBattleChar, baseDamage, false, PlusPenetration:100,HealingPro:true);
                    break;
                case 2:
                    battleChar.Damage(this.MyChar.GetBattleChar, baseDamage*4, false, PlusPenetration: 100, HealingPro: true);
                    break;
                case 3:
                    battleChar.Damage(this.MyChar.GetBattleChar, baseDamage*12, false, PlusPenetration: 100, HealingPro: true);
                    break;
            }*/
            switch (num)
            {
                case 1:
                    battleChar.Damage(this.MyChar.GetBattleChar, baseDamage, false, Pain: true);
                    break;
                case 2:
                    battleChar.Damage(this.MyChar.GetBattleChar, baseDamage * 4, false, Pain: true);
                    break;
                case 3:
                    battleChar.Damage(this.MyChar.GetBattleChar, baseDamage * 12, false, Pain: true);
                    break;
            }
        }
    }
    public class B_Operator_P_1_Boss : Buff
    {
        public P_Operator_1 MainBuff;
        public override void Init()
        {
            base.Init();
            this.MainBuff_Check();
        }
        public bool MainBuff_Check()
        {
            if (MainBuff == null)
            {
                MainBuff = this.MyChar.GetBattleChar.BuffReturn("P_Operator_1") as P_Operator_1;
            }
            return MainBuff != null;
        }
    }
    public class B_Operator_P_1_Alpha_Boss : B_Operator_P_1_Boss, IP_TurnEnd
    {
        //P_Operator_1 MainBuff;
        //public bool MainBuff_Check()
        //{
        //    if (MainBuff == null)
        //    {
        //        MainBuff = this.MyChar.GetBattleChar.BuffReturn("P_Operator_1") as P_Operator_1;
        //    }
        //    return MainBuff != null;
        //}
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    //if (Hint == null)
        //    //{
        //    //    Hint = UnityEngine.Object.Instantiate<GameObject>(new GDEGameobjectDatasData("GameObject_B_Operator_P_1_Alpha_Boss" 
        //    //        ).Gameobject, BattleSystem.instance.MainUICanvas.transform);
        //    //}
        //    //Delay++;
        //    //if (MainBuff != null && Hint != null && Delay >= 10)
        //    //{
        //    //    if (MainBuff.AlphaChar != null && !MainBuff.AlphaChar.IsDead)
        //    //    {
        //    //        Hint.SetActive(true);
        //    //        Hint.transform.DOMove(MainBuff.AlphaChar.GetPos(), 0.5f, false);
        //    //    }
        //    //    else
        //    //    {
        //    //        Hint.SetActive(false);
        //    //    }
        //    //    Delay = 0;
        //    //}
        //}
        //GameObject Hint;
        //int Delay;

        public void TurnEnd()
        {
            if (MainBuff_Check() && MainBuff.AlphaChar != null && !MainBuff.AlphaChar.IsDead)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                {
                    if (battleChar != MainBuff.AlphaChar)
                    {
                        battleChar.BuffRemove("B_Operator_P_1_Alpha", true);
                    }
                }
                MainBuff.AlphaChar.BuffAdd("B_Operator_P_1_Alpha", this.MyChar.GetBattleChar, false, 300);
                MainBuff.AlphaChar.BuffRemove("B_Operator_P_1_Alpha_Ally", true);
                if (!((this.MyChar.GetBattleChar as BattleEnemy).Ai as AI_Operator).hasVirMoved)
                {
                    ((this.MyChar.GetBattleChar as BattleEnemy).Ai as AI_Operator).hasVirMoved = true;
                    BattleSystem.DelayInput(OperatorText.VirMove(this.MyChar.GetBattleChar));
                }
            }
            //this.SelfDestroy();
        }
        public override string DescExtended()
        {
            if (MainBuff_Check() && this.MainBuff.AlphaChar != null && !this.MainBuff.AlphaChar.IsDead)
            {
                return base.DescExtended().Replace("&target", this.MainBuff.AlphaChar.Info.Name);
            }
            return base.DescExtended().Replace("&target", "");
        }
    }
    public class B_Operator_P_1_Beta_Boss : B_Operator_P_1_Boss, IP_TurnEnd
    {
        //P_Operator_1 MainBuff;
        //public bool MainBuff_Check()
        //{
        //    if (MainBuff == null)
        //    {
        //        MainBuff = this.MyChar.GetBattleChar.BuffReturn("P_Operator_1") as P_Operator_1;
        //    }
        //    return MainBuff != null;
        //}
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    if (MainBuff == null)
        //    {
        //        MainBuff = this.MyChar.GetBattleChar.BuffReturn("P_Operator_1") as P_Operator_1;
        //    }
        //    if (Hint == null)
        //    {
        //        Hint = UnityEngine.Object.Instantiate<GameObject>(new GDEGameobjectDatasData("GameObject_B_Operator_P_1_Beta_Boss"
        //            ).Gameobject, global::BattleSystem.instance.MainUICanvas.transform);
        //    }
        //    Delay++;
        //    if (MainBuff != null && Hint != null && Delay >= 10)
        //    {
        //        if (MainBuff.BetaChar != null && !MainBuff.BetaChar.IsDead)
        //        {
        //            Hint.SetActive(true);
        //            Hint.transform.DOMove(MainBuff.BetaChar.GetPos(), 0.5f, false);
        //        }
        //        else
        //        {
        //            Hint.SetActive(false);
        //        }
        //        Delay = 0;
        //    }
        //
        //}
        //GameObject Hint;
        //int Delay;
        public void TurnEnd()
        {
            if (MainBuff_Check() && MainBuff.BetaChar != null && !MainBuff.BetaChar.IsDead)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                {
                    if (battleChar != MainBuff.BetaChar)
                    {
                        battleChar.BuffRemove("B_Operator_P_1_Beta", true);
                    }
                }
                MainBuff.BetaChar.BuffAdd("B_Operator_P_1_Beta", this.MyChar.GetBattleChar, false, 300);
                MainBuff.BetaChar.BuffRemove("B_Operator_P_1_Beta_Ally", true);
            }
            //this.SelfDestroy();
        }
        public override string DescExtended()
        {
            if (MainBuff_Check() && MainBuff.BetaChar != null && !MainBuff.BetaChar.IsDead)
            {
                return base.DescExtended().Replace("&target", MainBuff.BetaChar.Info.Name);
            }
            return base.DescExtended().Replace("&target", "");
        }
    }
    public class B_Operator_P_1_Gamma_Boss : B_Operator_P_1_Boss, IP_TurnEnd
    {
        //P_Operator_1 MainBuff;
        //public bool MainBuff_Check()
        //{
        //    if (MainBuff == null)
        //    {
        //        MainBuff = this.MyChar.GetBattleChar.BuffReturn("P_Operator_1") as P_Operator_1;
        //    }
        //    return MainBuff != null;
        //}
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    if (MainBuff == null)
        //    {
        //        MainBuff = this.MyChar.GetBattleChar.BuffReturn("P_Operator_1") as P_Operator_1;
        //    }
        //    if (Hint == null)
        //    {
        //        Hint = UnityEngine.Object.Instantiate<GameObject>(new GDEGameobjectDatasData("GameObject_B_Operator_P_1_Gamma_Boss"
        //            ).Gameobject, global::BattleSystem.instance.MainUICanvas.transform);
        //    }
        //    Delay++;
        //    if (MainBuff != null && Hint != null && Delay >= 10)
        //    {
        //        if (MainBuff.GammaChar != null && !MainBuff.GammaChar.IsDead)
        //        {
        //            Hint.SetActive(true);
        //            Hint.transform.DOMove(MainBuff.GammaChar.GetPos(), 0.5f, false);
        //        }
        //        else
        //        {
        //            Hint.SetActive(false);
        //        }
        //        Delay = 0;
        //    }
        //
        //}
        //GameObject Hint;
        //int Delay;
        public void TurnEnd()
        {
            if (MainBuff_Check() && MainBuff.GammaChar != null && !MainBuff.GammaChar.IsDead)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                {
                    if (battleChar != MainBuff.GammaChar)
                    {
                        battleChar.BuffRemove("B_Operator_P_1_Gamma", true);
                    }
                }
                MainBuff.GammaChar.BuffAdd("B_Operator_P_1_Gamma", this.MyChar.GetBattleChar, false, 300);
                MainBuff.GammaChar.BuffRemove("B_Operator_P_1_Gamma_Ally", true);
            }
            //this.SelfDestroy();
        }
        public override string DescExtended()
        {
            if (MainBuff_Check())
            {
                string res = base.DescExtended();
                foreach(BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
                {
                    if (MainBuff.GammaDict.ContainsKey(battleChar))
                    {
                        res = res + "\n" + battleChar.Info.Name + ": " + MainBuff.GammaDict[battleChar];
                    }
                }
                if (MainBuff.GammaChar != null && !MainBuff.GammaChar.IsDead)
                {
                    return res.Replace("&target", MainBuff.GammaChar.Info.Name);
                }
            }
            return base.DescExtended().Replace("&target", "");

        }
    }
    public class B_Operator_P_1_Virus : Buff
    {
        public override void BuffStat()
        {
            base.BuffStat();
            if (this.TimeUseless)
            {
                this.Timer.fillAmount = 0;
            }
        }
    }
}

