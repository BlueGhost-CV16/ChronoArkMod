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
	/// 无名的妖精骑士
	/// 受到攻击后，给予攻击者1层冻伤。
	/// </summary>
    public class B_Daiyousei_Blue_P:Buff, IP_Hit, IP_Dodge
    {
        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (SP.SkillData.IsDamage)
            {
                SP.SkillData.Master.BuffAdd("B_Daiyousei_Blue_T_0", this.BChar);
            }
        }
        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            if (Char == this.BChar && SP.SkillData.IsDamage)
            {
                SP.SkillData.Master.BuffAdd("B_Daiyousei_Blue_T_0", this.BChar);
            }
        }
    }
}