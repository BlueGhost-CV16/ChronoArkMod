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
    /// 原初之希望
    /// 使用固定能力时，解除此增益并恢复1点费用。
    /// </summary>
    public class B_Koakuma_Knight_1 : Buff, IP_SkillUse_BasicSkill
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void SkillUseBasicSkill(Skill skill)
        {
            if (skill.Master == this.BChar)
            {
                this.SelfDestroy();
                this.BChar.MyTeam.AP++;
            }
        }
    }
}