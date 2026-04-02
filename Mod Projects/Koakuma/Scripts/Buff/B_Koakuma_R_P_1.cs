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
namespace Koakuma
{
    /// <summary>
    /// 司书契约
    /// 如果在阅读中，抽取了自身的技能，获得1次等待次数。
    /// 如果在阅读中，选择将自身的技能置入牌库底，获得1次交换次数。
    /// </summary>
    public class B_Koakuma_R_P_1 : Buff, IP_Read_Draw_Koakuma, IP_Read_After_Koakuma
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void Read(Skill Skill)
        {
            if (Skill.Master == this.BChar)
            {
                this.BChar.MagicPower_Change(1);
                //BattleSystem.instance.AllyTeam.WaitCount++;
            }
        }
        public void Readed(Skill Skill)
        {
            if (Skill.Master == this.BChar)
            {
                BattleSystem.instance.AllyTeam.WaitCount++;
                //BattleSystem.instance.AllyTeam.DiscardCount++;
            }
        }
    }
}