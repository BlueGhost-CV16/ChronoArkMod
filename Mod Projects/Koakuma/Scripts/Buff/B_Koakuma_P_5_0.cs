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
	/// 芙蓉石的加护
	/// 攻击时造成伤害的15%转化为体力值。
	/// </summary>
    public class B_Koakuma_P_5_0 : Buff, IP_SkillUse_Target
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusPerStat.Damage = 15;
            this.PlusStat.RES_CC = 15;
            this.PlusStat.RES_DEBUFF = 15;
            this.PlusStat.RES_DOT = 15;
        }
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (DMG != 0 && Misc.PerToNum(DMG, 15f) >= 1f)
            {
                this.BChar.Heal(this.BChar, Misc.PerToNum(DMG, 15f), false);
            }
        }
    }
}