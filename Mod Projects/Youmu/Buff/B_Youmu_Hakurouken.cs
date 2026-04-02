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
namespace Youmu
{
    /// <summary>
    /// 破甲
    /// 受到的痛苦伤害等量增加防御力降低的量。
    /// </summary>
    public class B_Youmu_Hakurouken : Buff, IP_DamageTakeChange
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.def = (-5f * this.StackNum);
        }
        public int DamageTakeChange(BattleChar Hit, BattleChar User, int Dmg, bool Cri, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
        {
            int result; 
            if (NODEF && !Preview)
            {
                float num = 0f;
                foreach (Buff buff in this.BChar.GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, false, false))
                {
                    if (buff.PlusStat.def < 0f)
                    {
                        num -= buff.PlusStat.def;
                    }
                }
                Dmg += (int)((double)Dmg * ((double)num * 0.01));
                result = Dmg;
            }
            else
            {
                result = Dmg;
            }
            return result;
        }
    }
}