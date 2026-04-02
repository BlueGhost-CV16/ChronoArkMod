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
	/// 「反魂蝶 -三分咲-」
	/// 对所有敌人造成&a（100%攻击力）的痛苦伤害。
	/// </summary>
    public class S_Yuyuko_R_1:Skill_Extended
    {
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", ((int)(this.BChar.Info.get_stat.atk * 0.5f)).ToString());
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
            foreach (BattleChar battleChar in Target.MyTeam.Chars)
            {
                battleChar.Damage(this.BChar, (int)(this.BChar.Info.get_stat.atk * 0.5f), this.BChar.GetCri(battleChar), true);
            }
            yield break;
        }
    }
}