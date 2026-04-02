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
	/// 「红宝石之书」
	/// 恢复指向友军的体力极限。
	/// </summary>
    public class S_Koakuma_P_1_0 : Skill_Extended_SelectBook
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (Targets[0].HP < Targets[0].Recovery)
            {
                int num = Targets[0].Recovery - Targets[0].HP;
                Targets[0].Heal(this.BChar, (float)num, false);
            }
            if (this.BChar.HP < this.BChar.Recovery)
            {
                int num = this.BChar.Recovery - this.BChar.HP;
                this.BChar.Heal(this.BChar, (float)num, false);
            }
        }
    }
}