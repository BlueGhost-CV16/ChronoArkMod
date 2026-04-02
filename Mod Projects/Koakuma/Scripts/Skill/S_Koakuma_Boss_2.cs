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
using NLog.Targets;
namespace Koakuma
{
    /// <summary>
    /// 魔导「百万出力战争之剑」
    /// 优先攻击防御位角色，如果队伍中不存在防御位角色则无视防御，必定命中，必定暴击。
    /// </summary>
    public class S_Koakuma_Boss_2 : Skill_Extended, IP_DamageChange, IP_TargetAI, IP_PlayerTurn
    {
        bool Cri_Hit = false;
        BattleChar Target_T;
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.Info.GetData.Role.Key == GDEItemKeys.CharRole_Role_Tank)
                {
                    Cri_Hit = true;
                    this.PlusSkillStat.Penetration = 100;
                    break;
                }
            }
        }
        public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
        {
            if (!Target.NullCheck() && Cri_Hit)
            {
                Cri = true;
            }
            return Damage;
        }
        public override bool TargetHit(BattleChar Target)
        {
            return Cri_Hit;
        }
        public List<BattleChar> TargetAI(BattleEnemy MyBchar)
        {
            if (Target_T != null && !Target_T.IsDead)
            {
                if (Target_T.Info.GetData.Role.Key == GDEItemKeys.CharRole_Role_Tank != Cri_Hit)
                {
                    return new List<BattleChar>
                    {
                        Target_T
                    };
                }
            }
            List<BattleChar> Chars_T = new List<BattleChar>();
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.Info.GetData.Role.Key == GDEItemKeys.CharRole_Role_Tank)
                {
                    Chars_T.Add(battleChar);
                }
            }
            if (Chars_T.Count > 0)
            {
                Cri_Hit = false;
                Target_T = Chars_T.Random(this.BChar.GetRandomClass().Target);
                return new List<BattleChar>
                {
                    Target_T
                };
            }
            Cri_Hit = true;
            Target_T = BattleSystem.instance.AllyList.Random(this.BChar.GetRandomClass().Target);
            return new List<BattleChar>
            {
                Target_T
            };
        }
        public void Turn()
        {
            Target_T = null;
        }
    }
}