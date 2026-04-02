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
namespace AkiSister
{
    /// <summary>
    /// 秋福寿草
    /// 闪避失败后，额外进行一次闪避判定，如果在额外判定中成功闪避，视为该次攻击被成功闪避了。
    /// </summary>
    public class AkiSizuha_Flowers : EquipBase, IP_Dodge_Aki, IP_DamageTakeChange
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.dod = 15f;
            this.PlusStat.HIT_DOT = 15f;
        }
        public void DodgeAki(BattleChar Comer, BattleChar Taker, SkillParticle SP, ref bool Dodged)
        {
            if (!Comer.Info.Ally && Taker == this.BChar && !Dodged && SP.SkillData.IsDamage && !SP.SkillData.MySkill.NODOD)
            {
                Dodged = this.DodgeCheckAki(Taker, SP);
            }
        }
        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            if (Hit == this.BChar && Dmg > 0 && NODEF && !Preview && this.DodgeCheckAki(this.BChar, ReCheck: true))
            {
                //this.DodgeTimeAdd();
                return 0;
            }
            else
            {
                return Dmg;
            }
        }
        //public void Dodge(BattleChar Char, SkillParticle SP)
        //{
        //    if (Char == this.BChar)
        //    {
        //        this.DodgeTimeAdd();
        //    }
        //}
        public void DodgeTimeAdd()
        {
            this.Dodge_time++;
            EffectView.TextOutSimple(this.BChar, ModManager.getModInfo("AkiSister").localizationInfo.SyetemLocalizationUpdate("BattleDia/AkiSizuha_Flowers/Dodge"));
            if (this.Dodge_time >= 30)
            {
                for (int i = 0; i < this.MyChar.Equip.Count; i++)
                {
                    if (this.MyChar.Equip[i] == this.MyItem)
                    {
                        this.MyChar.Equip[i] = ItemBase.GetItem("AkiSizuha_Flowers_Gold");
                    }
                }
            }
        }
        public bool DodgeCheckAki(BattleChar Taker, SkillParticle SP = null, bool ReCheck = false)
        {
            int num;
            if (SP == null)
            {
                num = (int)Taker.Info.get_stat.dod;
            }
            else
            {
                num = Taker.HitPerNum(SP.UseStatus, SP.SkillData, false);
            }
            if (num > 100)
            {
                num = 100;
            }
            else if (num < 0)
            {
                num = 0;
            }
            int num1 = RandomManager.RandomInt(Taker.GetRandomClass().Dodge, 0, 100);
            bool result = num <= num1;
            if (ReCheck)
            {
                int num2 = RandomManager.RandomInt(Taker.GetRandomClass().Dodge, 0, 100);
                result = num <= num2;
            }
            if (result)
            {
                this.DodgeTimeAdd();
            }
            return result;
        }
        public int Dodge_time = 0;
    }
}