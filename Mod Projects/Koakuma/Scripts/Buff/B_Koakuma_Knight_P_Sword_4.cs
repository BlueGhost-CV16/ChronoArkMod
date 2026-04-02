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
    /// 谦卑
    /// 放逐牌库中的技能每被移除1张，获得1点魔力。
    /// 当前魔力：&a。
    /// </summary>
    public class B_Koakuma_Knight_P_Sword_4 : Buff, IP_DamageChange
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (SkillD.Master == this.BChar && !Target.Info.Ally)
            {
                this.SelfStackDestroy();
                this.BChar.MagicPower_Change(2);
                return Damage * 2;
            }
            return Damage;
        }
    }
}