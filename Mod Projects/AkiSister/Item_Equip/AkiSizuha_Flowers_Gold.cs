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
using Steamworks;
using System.Xml.Serialization;
using BasicMethods;
namespace AkiSister
{
    /// <summary>
    /// 秋福寿草
    /// 该角色的闪避率可以突破上限。
    /// 受到痛苦伤害时，进行一次闪避判定，如果成功则使受到的伤害变为0。
    /// 闪避判定失败后，额外进行一次闪避判定并以额外判定的结果作为最终的结果。（额外的闪避判定不会再次触发额外判定）
    /// <color=#00FFFF>嫩黄色的可爱小花，纪念勇于为他人献身之人。
    /// 花语：替身</color>
    /// </summary>
    public class AkiSizuha_Flowers_Gold : EquipBase, IP_DamageTakeChange, IP_Dodge_Aki, IP_OnGetCharStat, IP_BattleStart_Ones
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.dod = 20f;
            this.PlusStat.HIT_DOT = 20f;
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
            if (Hit == this.BChar && Dmg > 0 && NODEF && !Preview && this.DodgeCheckAki(this.MyChar.GetBattleChar, ReCheck: true))
            {
                return 0;
            }
            else
            {
                return Dmg;
            }
        }
        public void OnGetCharStat(Character character, ref Stat result)
        {
            if (BattleSystem.instance != null && result.dod >= 80 && character.KeyData == this.MyChar.KeyData)
            {
                //BasicMethods.USTDebug.Log((result.dod).ToString());
                result.dod = CustomMethods.AkiSister_StatDodge(character);
                //result.dod = Dodge;
            }
        }
        public void BattleStart(BattleSystem Ins)
        {
            BasicMethods.CustomMethods.AddGetStatIP(this);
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
        public void DodgeTimeAdd()
        {
            EffectView.TextOutSimple(this.BChar, ModManager.getModInfo("AkiSister").localizationInfo.SyetemLocalizationUpdate("BattleDia/AkiSizuha_Flowers/Dodge"));
        }
        [XmlIgnore]
        public bool IsFieldEffect { get => _IsFieldEffect; set => _IsFieldEffect = value; }
        [XmlIgnore]
        private bool _IsFieldEffect = false;

        //public int Dodge_time = 0;
        //public int Fixed_count = 0;
        //private float Dodge = 90;
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    this.Fixed_count++;
        //    if (BattleSystem.instance != null && this.Fixed_count >= 20)
        //    {
        //        Dodge = AkiSister_StatDodge(this.BChar.Info);
        //    }
        //}
    }
}