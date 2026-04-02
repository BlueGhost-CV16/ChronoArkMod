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
    /// 魔法狂欢！
    /// 友军使用固定能力时，魔力2：释放1次指向所有敌人，没有倒计时的魔法「杰克爆弹」。
    /// </summary>
    public class B_Koakuma_R_2 : Buff, IP_SkillUse_BasicSkill
    {
        public void SkillUseBasicSkill(Skill skill)
        {
            if (this.BChar.MagicPower_Change(-2))
            {
                BattleSystem.DelayInput(this.Attack());
            }
        }
        public IEnumerator Attack()
        {
            yield return new WaitForSecondsRealtime(0.2f);
            Skill skill = Skill.TempSkill("S_Koakuma_7_0").CloneSkill(false, this.BChar);
            skill.FreeUse = true;
            //skill.MySkill.Effect_Target.DMG_Base = (int)(0.5 * this.MySkill.MySkill.Effect_Target.DMG_Base);
            //skill.MySkill.Effect_Target.DMG_Per = (int)(0.5 * this.MySkill.MySkill.Effect_Target.DMG_Per);
            if (BattleSystem.instance.EnemyList.Count > 0)
            {
                this.BChar.ParticleOut(skill, BattleSystem.instance.EnemyList.Random(this.BChar.GetRandomClass().Main));
            }
            yield return new WaitForFixedUpdate();
        }
    }
}