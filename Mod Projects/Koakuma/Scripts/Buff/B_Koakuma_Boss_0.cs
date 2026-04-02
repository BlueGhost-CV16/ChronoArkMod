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
using System.Windows.Forms;
namespace Koakuma
{
    /// <summary>
    /// 另一个世界的魔盒
    /// 8个随机抽取
    /// </summary>
    public class B_Koakuma_Boss_0 : Buff, IP_DamageTakeChange, IP_PlayerTurn, IP_PlayerTurn_1, IP_DamageCriCheck, IP_Dodge_Koakuma, IP_BuffUpdate, IP_HPChange1, IP_ChangeCantDraw
    {
        private BV_Koakuma_Boss _MainP;
        public BV_Koakuma_Boss MainP
        {
            get
            {
                if (this._MainP != null)
                {
                    return this._MainP;
                }
                if (BattleSystem.instance == null || this.BChar == null)
                {
                    return null;
                }
                if (BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>() != null)
                {
                    _MainP = BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>();
                    _MainP.MainBoss = this.BChar;
                    return _MainP;
                }
                else
                {
                    BattleSystem.instance.BattleValues.Add(new BV_Koakuma_Boss());
                    _MainP.MainBoss = this.BChar;
                }
                return null;
            }
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            if (BattleSystem.instance != null)
            {
                if (BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>() == null)
                {
                    //Debug.Log("新建BV");
                    BattleSystem.instance.BattleValues.Add(new BV_Koakuma_Boss());
                }
                _MainP = BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>();
                MainP.MainBoss = this.BChar;
                if (!BattleSystem.instance.AllyTeam.LucyChar.BuffFind("B_Koakuma_Boss_0_Lucy"))
                {
                    BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_Koakuma_Boss_0_Lucy", this.BChar, true);
                }
            }
        }
        public override string DescExtended()
        {
            string text = "";
            for (int i = 0; i < 8; i++)
            {
                string list = "\n" + Misc.InputColor(CustomMethods.KoakumaLanguage("Battle/Description/B_Koakuma_Boss_0_" + i.ToString()), MainP.PassiveList[i] ? "FFDA00FF" : "919191FF");
                //Debug.Log(MainP.PassiveList[i]);
                text += list;
            }
            return base.DescExtended().Replace("&a", MainP.BuffEffect_Num(MainP.MainBoss).ToString()).Replace("&b", text);
        }
        int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            Fixed_count++;
            if (Fixed_count >= 20)
            {
                Fixed_count = 0;
                if (MainP.PassiveList[0])
                {
                    foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
                    {
                        if (skill.ExtendedFind<SE_Koakuma_Boss_0>() == null)
                        {
                            skill.ExtendedAdd("SE_Koakuma_Boss_0");
                        }
                    }
                }
                //else
                //{
                //    foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
                //    {
                //        if (skill.ExtendedFind<SE_Koakuma_Boss_0>() != null)
                //        {
                //            skill.ExtendedDelete<SE_Koakuma_Boss_0>();
                //        }
                //    }
                //}
                if (MainP.PassiveList[1])
                {
                    foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars_Vanish)
                    {
                        if (battleChar.Recovery > battleChar.HP + 4)
                        {
                            if (battleChar.HP + 4 > 1)
                            {
                                battleChar.Recovery = battleChar.HP + 4;
                            }
                            else
                            {
                                battleChar.Recovery = 1;
                            }
                        }
                    }
                }
                if (MainP.PassiveList[6])
                {
                    foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
                    {
                        if (skill.ExtendedFind<SE_Koakuma_Boss_1>() == null)
                        {
                            skill.ExtendedAdd("SE_Koakuma_Boss_1");
                        }
                    }
                }
                else
                {
                    foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
                    {
                        if (skill.ExtendedFind<SE_Koakuma_Boss_1>() != null)
                        {
                            skill.ExtendedDelete<SE_Koakuma_Boss_1>();
                        }
                    }
                }
            }
        }
        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (!Preview && MainP.PassiveList[3])
            {
                BattleSystem.DelayInput(this.Del(Dmg));
                //if (NODEF)
                //{
                //    return 0;
                //}
            }
            return Dmg;
        }
        IEnumerator Del(int Dmg)
        {
            this.BChar.Heal(this.BChar, Dmg / 3, false);
            yield break;
        }
        public void ChangeCantDraw(ref bool CantDraw)
        {
            if (BattleSystem.instance.AllyTeam.Skills_Deck.Count == 0 && MainP.PassiveList[2])
            {
                CantDraw = true;
            }
        }
        public void Turn()
        {
            MainP.Passive_Clear();
            List<int> list = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 7 };
            foreach (int i in list.Random<int>(MainP.MainBoss.GetRandomClass().Main, MainP.BuffEffect_Num(MainP.MainBoss)))
            {
                MainP.PassiveList[i] = true;
            }
        }
        public void Turn1()
        {
            PassiveUpdate();
        }
        public void DamageCriCheck(BattleChar Hit, BattleChar User, int Dmg, ref bool Cri, bool Pain, bool NOEFFECT = false)
        {
            if (MainP.PassiveList[5])
            {
                Cri = false;
            }
        }
        public void DodgeKoakuma(BattleChar Comer, BattleChar Taker, SkillParticle SP, ref bool Dodged)
        {
            Dodged = !MainP.PassiveList[5] && Dodged;
        }
        public void BuffUpdate(Buff MyBuff)
        {
            //if (MyBuff.BuffData.Debuff)
            //{
            if (MainP.PassiveList[7])
            {
                if (!MyBuff.BuffExtended.Any((Buff_Ex b) => b.BuffExKey == "BE_Koakuma_Boss_0"))
                {
                    MyBuff.AddBuffEx(new BE_Koakuma_Boss_0());
                }
            }
            else
            {
                foreach (Buff_Ex buff_Ex in MyBuff.BuffExtended)
                {
                    if (buff_Ex.BuffExKey == "BE_Koakuma_Boss_0")
                    {
                        MyBuff.BuffExtended.Remove(buff_Ex);
                        break;
                    }
                }
                //if (MyBuff.BuffExtended.Any((Buff_Ex b) => b.BuffExKey == "BE_Koakuma_Boss_0"))
                //{
                //    MyBuff.BuffExtended.Remove((Buff_Ex b) => b.BuffExKey == "BE_Koakuma_Boss_0"));
                //}
            }
            //}
        }
        public void HPChange1(BattleChar Char, bool Healed, int PreHPNum, int NewHPNum)
        {
            if (Char == this.BChar && !Healed && this.BChar.HP < this.BChar.GetStat.maxhp * 0.49 && !this.BChar.BuffFind("B_Koakuma_Boss_0_Heal"))
            {
                int num = BattleSystem.instance?.EnemyTeam?.AliveChars_Vanish?.FindAll((BattleChar a) => a.Info.KeyData == "Enemy_Koakuma_GhostBook")?.Count ?? 0;
                if (MainP.Healed_Count < num + 1)
                {
                    MainP.Healed_Count++;
                    this.BChar.BuffAdd("B_Koakuma_Boss_0_Heal", this.BChar);
                    this.BChar.HP = (int)(this.BChar.GetStat.maxhp * 0.49);
                    MainP.Passive_Clear();
                    List<int> list = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 7 };
                    foreach (int i in list.Random<int>(MainP.MainBoss.GetRandomClass().Main, MainP.BuffEffect_Num(MainP.MainBoss)))
                    {
                        MainP.PassiveList[i] = true;
                    }
                    PassiveUpdate();
                }
            }
        }
        public void PassiveUpdate()
        {
            if (MainP.PassiveList[4])
            {
                foreach (BattleChar battleChar in BattleSystem.instance.EnemyList)
                {
                    //List<BattleChar> list1 = new List<BattleChar>();
                    //Skill skill = Skill.TempSkill("S_Koakuma_Boss_P", battleChar, battleChar.MyTeam);
                    //list1.AddRange((battleChar as BattleEnemy).Ai.TargetSelect(skill));
                    //BattleSystem.instance.EnemyCastEnqueue(battleChar as BattleEnemy, skill, list1, BattleSystem.instance.AllyTeam.TurnActionNum + 2);
                    BattleSystem.DelayInput(BasicMethods.CustomMethods.AddSkillToEnemyQueue("S_Koakuma_Boss_P", battleChar, battleChar as BattleEnemy, 2));
                }
                BattleSystem.instance.AllyTeam.Draw(1);
            }
            List<BattleChar> allChar = new List<BattleChar>();
            allChar.AddRange(BattleSystem.instance.EnemyTeam.AliveChars);
            allChar.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
            foreach (BattleChar battleChar1 in allChar)
            {
                foreach (Buff buff in battleChar1.GetBuffs(BattleChar.GETBUFFTYPE.ALL, true))
                {
                    if (MainP.PassiveList[7])
                    {
                        if (!buff.BuffExtended.Any((Buff_Ex b) => b.BuffExKey == "BE_Koakuma_Boss_0"))
                        {
                            buff.AddBuffEx(new BE_Koakuma_Boss_0());
                        }
                    }
                    else
                    {
                        foreach (Buff_Ex buff_Ex in buff.BuffExtended)
                        {
                            if (buff_Ex.BuffExKey == "BE_Koakuma_Boss_0")
                            {
                                buff.BuffExtended.Remove(buff_Ex);
                                break;
                            }
                        }
                    }
                    buff.BuffStatUpdate();
                }
            }
        }
    }
}