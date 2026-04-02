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
    /// 普通的魔法书
    /// 每回合结束时，魔力1：连锁治疗自身&a（75%治疗力）点体力值。战斗开始时获得2点魔力。
    /// </summary>
    public class Equip_Koakuma_MagicBook : EquipBase, IP_BattleStart_Ones, IP_TurnEnd
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.reg = 2f;
        }
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", ((int)(this.MyChar?.get_stat.reg * 0.75 ?? 7)).ToString());
        }
        public void BattleStart(BattleSystem Ins)
        {
            this.BChar.MagicPower_Change(2);
        }
        public void TurnEnd()
        {
            if (this.BChar.MagicPower_Change(-1))
            {
                this.BChar.Heal(this.BChar, (float)(this.BChar.GetStat.reg * 0.75), false, false, new BattleChar.ChineHeal());
            }
        }
    }
}