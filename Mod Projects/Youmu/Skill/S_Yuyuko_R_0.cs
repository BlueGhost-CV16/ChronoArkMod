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
	/// 「反魂蝶 -一分咲-」
	/// 同时对目标的左右造成50%的溅射伤害。
	/// </summary>
    public class S_Yuyuko_R_0:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.EnemyPreviewNoArrow = true;
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (Targets[0].MyLeftCharReturn() != Targets[0])
            {
                BattleSystem.DelayInput(this.Damage1(Targets[0].MyLeftCharReturn()));
            }
            if (Targets[0].MyRightCharReturn() != Targets[0] && Targets[0].MyRightCharReturn() != Targets[0].MyLeftCharReturn())
            {
                BattleSystem.DelayInput(this.Damage1(Targets[0].MyRightCharReturn()));
            }
            return;
        }
        public IEnumerator Damage1(BattleChar Target)
        {
            Skill skill = Skill.TempSkill("S_Yuyuko_R_0_0", this.BChar, this.BChar.MyTeam);
            this.BChar.ParticleOut(skill, Target);
            yield break;
        }
    }
}