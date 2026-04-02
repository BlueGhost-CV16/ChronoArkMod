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
	/// 「午夜魔法狂欢节」
	/// 使用时消耗所有魔力，每消耗2点魔力，释放1次指向所有敌人，没有倒计时的魔法「杰克爆弹」。
	/// </summary>
    public class S_Koakuma_R_2 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            int num = this.BChar.MagicPower_Count() / 3;
            for (int i = 0; i < num; i++)
            {
                this.BChar.MagicPower_Change(-3);
                BattleSystem.DelayInput(this.Attack());
            }
        }
        public IEnumerator Attack()
        {
            yield return new WaitForSecondsRealtime(0.2f);
            Skill skill = Skill.TempSkill("S_Koakuma_7_0", this.BChar, this.BChar.MyTeam).CloneSkill(false, this.BChar, null, true);
            skill.FreeUse = true;
            if (BattleSystem.instance.EnemyList.Count == 1)
            {
                skill.ExtendedAdd_Battle(new Extended_Cri100());
            }
            //skill.MySkill.Effect_Target.DMG_Base = (int)(0.5 * this.MySkill.MySkill.Effect_Target.DMG_Base);
            //skill.MySkill.Effect_Target.DMG_Per = (int)(0.5 * this.MySkill.MySkill.Effect_Target.DMG_Per);
            if (BattleSystem.instance.EnemyList.Count > 0)
            {
                this.BChar.ParticleOut(this.MySkill, skill, BattleSystem.instance.EnemyList.Random(this.BChar.GetRandomClass().Main));
            }
            yield return new WaitForFixedUpdate();
        }
    }
}