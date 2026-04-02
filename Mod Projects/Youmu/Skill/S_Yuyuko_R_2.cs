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
	/// 「反魂蝶 -五分咲-」
	/// 对所有敌人造成&a（50%攻击力）点可以暴击的痛苦伤害。
	/// </summary>
    public class S_Yuyuko_R_2:Skill_Extended
    {
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", ((int)(this.BChar.Info.get_stat.atk * 0.75)).ToString());
        }
        public override void Init()
        {
            base.Init();
            this.EnemyPreviewNoArrow = true;
            this.OnePassive = true;
        }
        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            BattleSystem.DelayInputAfter(this.Damage1(hit));
            return;
        }
        public IEnumerator Damage1(BattleChar Target)
        {
            yield return new WaitForSecondsRealtime(0.1f);
            //foreach (BattleChar battleChar in Target.MyTeam.Chars)
            //{
            Target.Damage(this.BChar, (int)(this.BChar.Info.get_stat.atk * 0.75), this.BChar.GetCri(Target), true);
            //}
            yield break;
        }
    }
}