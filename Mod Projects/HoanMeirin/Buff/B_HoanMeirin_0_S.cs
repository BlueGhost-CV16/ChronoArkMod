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
    /// 虎劲
    /// 使用技能后解除1层。
    /// </summary>
    public class B_HoanMeirin_0_S : Buff, IP_SkillUse_User
    {
        public override void Init()
        {
            base.Init();
            this.PlusStat.cri = 100f;
        }
        public void SkillUse(Skill SkillD, List<BattleChar> Targets)
        {
            if (SkillD.IsDamage || SkillD.IsHeal)
            {
                base.SelfStackDestroy();
            }
        }
    }
}