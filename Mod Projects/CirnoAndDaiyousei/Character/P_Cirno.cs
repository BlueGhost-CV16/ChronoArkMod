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
namespace CirnoAndDaiyousei
{
    /// <summary>
    /// 琪露诺
    /// Passive:
    /// 敌人出现时，对其施加一层冻伤debuff。
    /// 每次击中敌人，给予其1层冻伤debuff。
    /// 自身处于冻结状态时，更容易受到敌人攻击，并且受击时给予所有敌人1层冻伤。
    /// </summary>
    public class P_Cirno : Passive_Char, IP_EnemyAwake, IP_BuffAdd, IP_BuffRemove, IP_Hit, IP_Dodge, IP_BattleStart_Ones//, IP_DrawNumChange, IP_LevelUp
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void EnemyAwake(BattleChar Enemy)
        {
            //if (!Battle_Start)
            //{
            //    if ((CharacterSkinData.GetEnableSkinData("Cirno")?.Key) == "Cirno_Explorer")
            //    {
            //        Cirno_Skin = true;
            //    }
            //}
            Enemy.BuffAdd("B_Cirno_0", this.BChar);
        }
        public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
        {
            if (BuffTaker == this.BChar && addedbuff.BuffData.Key == "B_Cirno_T_1")
            {
                this.PlusStat.AggroPer = 80;
                Frozen = true;
            }
        }
        public void BuffRemove(BattleChar buffMaster, Buff buff)
        {
            if (buffMaster == this.BChar && buff.BuffData.Key == "B_Cirno_T_1")
            {
                this.PlusStat.AggroPer = 0;
                Frozen = false;
            }
        }
        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (Frozen && SP.SkillData.IsDamage)
            {
                foreach (BattleChar enemy in BattleSystem.instance.EnemyList)
                {
                    enemy.BuffAdd("B_Cirno_0", this.BChar);
                }
            }
        }
        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            if (Frozen && Char == this.BChar && SP.SkillData.IsDamage)
            {
                foreach (BattleChar enemy in BattleSystem.instance.EnemyList)
                {
                    enemy.BuffAdd("B_Cirno_0", this.BChar);
                }
            }
        }
        public void BattleStart(BattleSystem Ins)
        {
            if (BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Daiyousei_EX());
            }
            //if ((CharacterSkinData.GetEnableSkinData("Cirno")?.Key) == "Cirno_Explorer")
            //{
            //    Cirno_Skin = true;
            //}
            //Battle_Start = true;
        }
        //public void LevelUp()
        //{
        //    if (!Skin_Check)
        //    {
        //        if (PlayData.TSavedata.GetCustomValue<DaiyouseiSkinCustomValue>() == null)
        //        {
        //            PlayData.TSavedata.AddCustomValue(new DaiyouseiSkinCustomValue());
        //        }
        //        if ((CharacterSkinData.GetEnableSkinData("Cirno")?.Key) == "Cirno_Explorer")
        //        {
        //            Cirno_Skin = true;
        //            PlayData.TSavedata.GetCustomValue<DaiyouseiSkinCustomValue>().CirnoSkin = true;
        //        }
        //        this.Skin_Check = true;
        //    }
        //}
        private bool Frozen = false;
        //private bool Skin_Check = false;
    }
}