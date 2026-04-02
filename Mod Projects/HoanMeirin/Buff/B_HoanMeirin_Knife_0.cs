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
namespace HoanMeirin
{
	/// <summary>
	/// 散气
	/// 受到暴击概率根据自身所带有的减益的“命中率减少”效果提升。
	/// </summary>
    public class B_HoanMeirin_Knife_0:Buff
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.hit = -4f;
            this.PlusStat.dod = -4f;
        }
        private int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            Fixed_count++;
            if (Fixed_count > 12)
            {
                float num = 0f;
                float num1 = 0f;
                foreach (Buff buff in this.BChar.GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, false, false))
                {
                    if (buff.PlusStat.hit < 0f)
                    {
                        num -= buff.PlusStat.hit;
                    }
                    if (buff.PlusStat.dod < 0f)
                    {
                        num1 -= buff.PlusStat.dod;
                    }
                }
                this.PlusStat.crihit = (int)num;
                this.PlusStat.CRIGetDMG = (int)num1;
            }
        }
    }
}