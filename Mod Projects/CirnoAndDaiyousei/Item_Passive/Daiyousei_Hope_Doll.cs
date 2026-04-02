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
    /// 充满希望的人偶
    /// 所有友军受到的治疗量增加2点。
    /// </summary>
    public class Daiyousei_Hope_Doll : PassiveItemBase, IP_HealChange//, IP_BattleStart_Ones
    {
        //public void BattleStart(BattleSystem Ins)
        //{
        //    foreach (BattleChar battleChar in Ins.AllyList) 
        //    {
        //        battleChar.BuffAdd("", battleChar);
        //    }
        //}
        public void HealChange(BattleChar Healer, BattleChar HealedChar, ref int HealNum, bool Cri, ref bool Force)
        {
            if (HealedChar.Info.Ally && HealNum > 0)
            {
                HealNum += 1;
                base.ShinyEffect();
            }
        }
    }
}