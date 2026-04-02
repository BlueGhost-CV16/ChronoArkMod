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
using PItem;
namespace Koakuma
{
    /// <summary>
    /// 另一个世界的魔盒
    /// 8个随机抽取
    /// </summary>
    public class B_Koakuma_Boss_0_Lucy : LucyBuff, IP_SkillUse_Team
    {
        private BV_Koakuma_Boss _MainP;
        BV_Koakuma_Boss MainP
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
                    return _MainP;
                }
                else
                {
                    BattleSystem.instance.BattleValues.Add(new BV_Koakuma_Boss());
                }
                return null;
            }
        }
        public override void Init()
        {
            base.Init();
            this.AllBuff = true;
            //BattleSystem.instance.AllyTeam.NeedCantDrawCheck = true;
            //this.OnePassive = true;
            //if (BattleSystem.instance != null)
            //{
            //    if (BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>() == null)
            //    {
            //        //Debug.Log("新建BV");
            //        BattleSystem.instance.BattleValues.Add(new BV_Koakuma_Boss());
            //    }
            //    _MainP = BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>();
            //    //if (!BattleSystem.instance.AllyTeam.LucyChar.BuffFind("B_Koakuma_Boss_0_Lucy"))
            //    //{
            //    //    BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_Koakuma_Boss_0_Lucy", this.BChar, true, 999);
            //    //}
            //}
        }
        int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            Fixed_count++;
            if (Fixed_count >= 20)
            {
                Fixed_count = 0; 
                if (!MainP.MainBoss.IsDead && !MainP.MainBoss.BuffFind("B_Koakuma_Boss_0"))
                {
                    BattleSystem.instance.AllyList.Random().ForceDead();
                    MainP.MainBoss.BuffAdd("B_Koakuma_Boss_0", MainP.MainBoss);
                }
                if (!MainP.MainBoss.IsDead && !MainP.MainBoss.BuffFind("B_Koakuma_Boss_P"))
                {
                    BattleSystem.instance.AllyList.Random().ForceDead();
                    MainP.MainBoss.BuffAdd("B_Koakuma_Boss_P", MainP.MainBoss);
                }
            }
        }
        public void SkillUseTeam(Skill skill)
        {
            if (MainP.PassiveList[0] && skill.NotCount && !skill.IsNowCasting)
            {
                this.BChar.MyTeam.TurnActionNum++;
                if (!BattleSystem.instance.EnemyCheck)
                {
                    BattleSystem.instance.StartCoroutine(BattleSystem.instance.EnemyTurn(false));
                }
            }
            if (MainP.PassiveList[2] && !skill.NotCount && !skill.IsNowCasting)
            {
                skill.Master.Overload--;
            }
        }
    }
}