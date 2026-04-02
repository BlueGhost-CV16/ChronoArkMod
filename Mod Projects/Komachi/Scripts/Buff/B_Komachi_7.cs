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
namespace Komachi
{
    /// <summary>
    /// 死神之眼
    /// 攻击敌人时，根据敌人的已损失血量的百分比，增加造成的伤害（最多100%）。
    /// </summary>
    public class B_Komachi_7 : Buff, IP_DamageChange
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusStat.Penetration = 50f;
        }
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (SkillD.Master == this.BChar && !Target.Info.Ally)
            {
                return Damage * (2 - Target.HP / Target.GetStat.maxhp);
            }
            else
            {
                return Damage;
            }
        }
    }
}