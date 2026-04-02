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
	/// 幽曲「埋骨于弘川 -神灵-」
	/// 场上每存在一个幽灵，重复释放一次。
	/// </summary>
    public class S_Yuyuko_9:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.EnemyPreviewNoArrow = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            bool flag = false;
            foreach (BattleChar BattleChar in BattleSystem.instance.EnemyList)
            {
                if (BattleChar.Info.KeyData == "Enemy_Yuyuko_Ghost")
                {
                    flag = true;
                    break;
                }
            }
            if (flag)
            {
                BattleSystem.DelayInput(this.AfterAttack(Targets[0]));
            }
        }
        public IEnumerator AfterAttack(BattleChar Target)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            Skill skill = Skill.TempSkill("S_Yuyuko_9", this.BChar, this.BChar.MyTeam);
            this.BChar.ParticleOut(skill, Target);
            yield break;
        }
    }
}