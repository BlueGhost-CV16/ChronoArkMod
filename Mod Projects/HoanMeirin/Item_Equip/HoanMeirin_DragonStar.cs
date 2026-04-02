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
    /// 龙星
    /// 造成暴击伤害后，获得自身下一个使用的治疗技能的治疗量增加30%的增益。
    /// 造成暴击治疗后，获得自身下一个使用的攻击技能的伤害量增加30%的增益。
    /// </summary>
    public class HoanMeirin_DragonStar : EquipBase, IP_SkillUse_Target
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.atk = 2f;
            this.PlusStat.reg = 2f;
            this.PlusStat.cri = 20f;
        }
        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (Cri)
            {
                if (SP.SkillData.IsDamage && !this.BChar.BuffFind("B_HoanMeirin_DragonStar_0_S"))
                {
                    this.BChar.BuffAdd("B_HoanMeirin_DragonStar_0_S", this.BChar);
                }
                if (SP.SkillData.IsHeal && !this.BChar.BuffFind("B_HoanMeirin_DragonStar_1_S"))
                {
                    this.BChar.BuffAdd("B_HoanMeirin_DragonStar_1_S", this.BChar);
                }
            }
        }
    }
}