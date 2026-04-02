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
using NLog.Targets;
namespace Koakuma
{
    /// <summary>
    /// 魔法「杰克爆弹」
    /// 倒计时期间，每使用一个费用消耗为0的技能，魔力2：立即向随机敌人释放该技能的复制。
    /// </summary>
    public class S_Koakuma_7 : Skill_Extended, IP_SkillUse_Team//, IP_SkillUseHand_Team
    {
        public override void Init()
        {
            base.Init();
            this.CountingExtedned = true;
        }
        //public void SKillUseHand_Team(Skill skill)
        //{
        //    if (skill.AP == 0 && this.MySkill.IsNowCounting && BattleSystem.instance.EnemyList.Count != 0 && this.BChar.MagicPower_Change(-1))
        //    {
        //        BattleSystem.DelayInput(this.Attack());
        //    }
        //}
        public void SkillUseTeam(Skill skill)
        {
            if ((skill.AP == 0 || (skill.AP == 1 && !skill.NotCount)) && this.MySkill.IsNowCounting && BattleSystem.instance.EnemyList.Count != 0 && this.BChar.MagicPower_Change(-1))
            {
                BattleSystem.DelayInput(this.Attack());
            }
        }
        public IEnumerator Attack()
        {
            yield return new WaitForSecondsRealtime(0.2f);
            Skill skill = this.MySkill.CloneSkill(false, this.BChar);
            skill.PlusHit = true;
            skill.FreeUse = true;
            this.BChar.ParticleOut(this.MySkill, skill, BattleSystem.instance.EnemyList.Random(this.BChar.GetRandomClass().Main));
            yield return new WaitForFixedUpdate();
        }
    }
}