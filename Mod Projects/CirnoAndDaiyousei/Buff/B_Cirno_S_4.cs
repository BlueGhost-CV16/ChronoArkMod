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
	/// 冰冻刀刃
	/// </summary>
    public class B_Cirno_S_4:Buff, IP_SkillUse_Target
    {
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (hit.HP >= 1 && base.StackNum >= 1 && SP.SkillData.IsDamage && hit.BuffAdd("B_Cirno_0", base.Usestate_F) != null)
            {
                base.StackDestroy();
            }
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", (base.Usestate_F.GetStat.HIT_DEBUFF + 100f).ToString());
        }
        public override void Init()
        {
            base.Init();
            this.PlusStat.Penetration = 50f;
            this.isStackDestroy = true;
        }
    }
}