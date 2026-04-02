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
using ChronoArkMod.ModEditor;
namespace Mokou
{
	/// <summary>
	/// 命中率降低
	/// </summary>
    public class B_Kaguya_T_2_1:Buff, IP_SkillUse_User
    {
        public override void BuffStat()
        {
            this.PlusStat.hit = (float)(-50 * base.StackNum);
        }
        public void SkillUse(Skill SkillD, List<BattleChar> Targets)
        {
            base.SelfStackDestroy();
        }
    }
}