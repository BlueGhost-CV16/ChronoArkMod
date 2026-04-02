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
    /// 魔导「极阻对空制退构筑」
    /// 优先攻击输出位角色，如果队伍中不存在输出位角色则对所有敌人释放。
    /// 攻击后，若目标不是濒死状态，则再次攻击目标，这次额外的攻击将造成痛苦伤害。
    /// </summary>
    public class S_Koakuma_Boss_6 : Skill_Extended, IP_TargetAI
    {
        bool Re_Attack = false;
        BattleChar Target_C;
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (Re_Attack)
            {
                Targets = BattleSystem.instance.AllyTeam.AliveChars;
            }
            foreach (BattleChar b in Targets)
            {
                BattleSystem.DelayInput(this.AfterAttack(b));
            }
        }
        public IEnumerator AfterAttack(BattleChar Target)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            if (Target.HP >= 1)
            {
                Skill skill = Skill.TempSkill("S_Koakuma_Boss_6_0", this.BChar, this.BChar.MyTeam);
                this.BChar.ParticleOut(skill, Target);
            }
            yield break;
        }
        public List<BattleChar> TargetAI(BattleEnemy MyBchar)
        {
            if (Target_C != null && !Target_C.IsDead)
            {
                if (Target_C.Info.GetData.Role.Key == GDEItemKeys.CharRole_Role_DPS != Re_Attack)
                {
                    return new List<BattleChar>
                    {
                        Target_C
                    };
                }
            }
            List<BattleChar> Chars_S = new List<BattleChar>();
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.Info.GetData.Role.Key == GDEItemKeys.CharRole_Role_DPS)
                {
                    Chars_S.Add(battleChar);
                }
            }
            if (Chars_S.Count > 0)
            {
                Re_Attack = false;
                Target_C = Chars_S.Random(this.BChar.GetRandomClass().Target);
                return new List<BattleChar>
                {
                    Target_C
                };
            }
            Re_Attack = true;
            Target_C = BattleSystem.instance.AllyList.Random(this.BChar.GetRandomClass().Target);
            return BattleSystem.instance.AllyTeam.AliveChars;
        }
    }
}