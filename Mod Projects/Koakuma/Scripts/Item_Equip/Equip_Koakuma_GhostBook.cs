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
    /// 亡灵之书
    /// 每回合开始时，魔力1：自身下一个技能的伤害量及恢复量+30%。
    /// 战斗开始时获得3点魔力，敌人死亡时获得1点魔力。
    /// </summary>
    public class Equip_Koakuma_GhostBook : EquipBase, IP_BattleStart_Ones, IP_SomeOneDead, IP_PlayerTurn_1
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.atk = 3f;
            this.PlusStat.reg = 3f;
        }
        public void BattleStart(BattleSystem Ins)
        {
            this.BChar.MagicPower_Change(3);
        }
        public void SomeOneDead(BattleChar DeadChar)
        {
            if (!DeadChar.Info.Ally)
            {
                this.BChar.MagicPower_Change(1);
            }
        }
        public void Turn1()
        {
            if (this.BChar.MagicPower_Change(-1))
            {
                this.BChar.BuffAdd("B_Koakuma_GhostBook", this.BChar);
            }
        }
    }
}