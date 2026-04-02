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
namespace Youmu
{
    /// <summary>
    /// 你使用了符卡！
    /// 造成的伤害将不会计入符卡获得。
    /// </summary>
    public class B_Youmu_SC : Buff, IP_Dodge, IP_Targeted//, IP_SkillUse_Team_Target
    {
        public void Dodge(BattleChar Char, SkillParticle SP)
        {
            BattleSystem.DelayInputAfter(Destroy());
            //this.SelfDestroy();
        }
        public void Targeted(Skill SkillD, List<BattleChar> Targets)
        {
            BattleSystem.DelayInputAfter(Destroy());
        }
        //public void SkillUseTeam_Target(Skill skill, List<BattleChar> Targets)
        //{
        //    BattleSystem.DelayInputAfter(Destroy());
        //}
        public IEnumerator Destroy()
        {
            yield return null;
            this.SelfDestroy();
            yield break;
        }
    }
}