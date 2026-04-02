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
using System.Runtime.InteropServices;
namespace Koakuma
{
    /// <summary>
    /// 魔导「岩融转化魔动炸裂」
    /// 优先攻击最左侧的目标。
    /// 如果攻击后目标没有陷入濒死，重复向右释放并增加50%的倍率，每个敌人最多受到1次攻击；反之，治疗自身造成伤害量的100%。
    /// </summary>
    public class S_Koakuma_Boss_8 : Skill_Extended, IP_TargetAI, IP_DamageChange
    {
        public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
        {
            base.AttackEffectSingle(hit, SP, DMG, Heal);
            hit.BuffAdd("B_Koakuma_Boss_8", this.BChar);
            if (hit.HP > 0)
            {
                BattleSystem.DelayInput(this.SkillAttackAnimation(hit));
            }
            else
            {
                BattleSystem.DelayInput(this.Del(DMG));
            }
        }
        public IEnumerator SkillAttackAnimation(BattleChar target)
        {
            yield return new WaitForSecondsRealtime(0.7f);
            int index = 0;
            for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
            {
                if (BattleSystem.instance.AllyTeam.AliveChars[i] == target)
                {
                    index = i;
                    break;
                }
            }
            List<BattleChar> allyList = BattleSystem.instance.AllyTeam.AliveChars;
            Skill skill = MySkill.CloneSkill(Perfect: true, BChar);
            //skill.PlusHit = true;
            if (allyList.Count == 1 && !allyList[0].BuffFind("B_Koakuma_Boss_8"))
            {
                BChar.ParticleOut(skill, allyList[0]);
                yield break;
            }
            if (index != allyList.Count - 1)
            {
                if (!allyList[index + 1].BuffFind("B_Koakuma_Boss_8"))
                {
                    BChar.ParticleOut(skill, allyList[index + 1]);
                    yield break;
                }
            }
            else if (!allyList[0].BuffFind("B_Koakuma_Boss_8"))
            {
                BChar.ParticleOut(skill, allyList[0]);
                yield break;
            }
            //foreach (BattleChar ally in allyList)
            //{
            //    if (!ally.BuffFind("B_Koakuma_Boss_8"))
            //    {
            //        BChar.ParticleOut(skill, ally);
            //        yield break;
            //    }
            //}
        }
        public IEnumerator Del(int DMG)
        {
            this.BChar.Heal(this.BChar, DMG, false);
            yield break;
        }
        public List<BattleChar> TargetAI(BattleEnemy MyBchar)
        {
            return new List<BattleChar>
            {
                BattleSystem.instance.AllyTeam.AliveChars[0]
            };
        }
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            int num = 2;
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.BuffFind("B_Koakuma_Boss_8"))
                {
                    num++;
                }
            }
            return Damage * num / 2;
        }
    }
}