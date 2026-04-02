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
	/// 蝶符「凤蝶纹的死枪」
	/// 攻击后，若目标不是濒死状态，则再次攻击目标，这次额外的攻击将造成痛苦伤害。
	/// </summary>
    public class S_Yuyuko_8:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.EnemyPreviewNoArrow = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInput(this.AfterAttack(Targets[0]));
        }
        public IEnumerator AfterAttack(BattleChar Target)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            if (Target.HP >= 1)
            {
                Skill skill = Skill.TempSkill("S_Yuyuko_8_0", this.BChar, this.BChar.MyTeam);
                //skill.ExtendedAdd("SE_Yuyuko_S_8");
                this.BChar.ParticleOut(skill, Target);
            }
            yield break;
        }
    }
}