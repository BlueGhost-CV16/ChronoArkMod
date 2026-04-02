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
namespace Mokou
{
	/// <summary>
	/// 神宝「蓬莱的玉枝　-梦色之乡-」
	/// 对目标两侧的角色造成50%的溅射伤害。
	/// </summary>
    public class S_Kaguya_5_4 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.EnemyPreviewNoArrow = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInput(this.Damage1(Targets[0].MyLeftCharReturn()));
            BattleSystem.DelayInput(this.Damage1(Targets[0].MyRightCharReturn()));
            return;
        }
        public IEnumerator Damage1(BattleChar Target)
        {
            Skill skill = Skill.TempSkill("S_Kaguya_5_4_0", this.BChar, this.BChar.MyTeam);
            this.BChar.ParticleOut(skill, Target);
            yield break;
        }
    }
}