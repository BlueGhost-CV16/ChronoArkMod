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
    /// 充满希望的发饰
    /// 受到治疗量大于0的治疗后，获得1层“希望”增益。
    /// </summary>
    public class Daiyousei_Hope_Hair_Accessory : EquipBase, IP_Healed
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.atk = 2f;
            this.PlusStat.hit = 5f;
            this.PlusStat.maxhp = 5;
        }
        public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
        {
            if (HealNum > 0 && HealedChar == this.BChar)
            {
                this.BChar.BuffAdd("B_Daiyousei_Hope_0", this.BChar);
            }
        }
    }
}