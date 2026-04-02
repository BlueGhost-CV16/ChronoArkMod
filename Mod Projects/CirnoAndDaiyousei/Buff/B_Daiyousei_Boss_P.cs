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
    /// 无名的妖精公主
    /// 友军受到攻击后，立刻对其进行一次&a（10%治疗力）的治疗。
    /// </summary>
    public class B_Daiyousei_Boss_P : Buff, IP_BattleStart_Ones//, IP_Dead
    {
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", this.BChar.Info.Name).Replace("&b", ((int)(this.BChar.Info.get_stat.reg * 0.1f)).ToString());
        }
        public void BattleStart(BattleSystem Ins)
        {
            foreach (BattleChar battleChar in BattleSystem.instance.EnemyList)
            {
                battleChar.BuffAdd("B_Daiyousei_P", this.BChar);
            }
        }
    }
}