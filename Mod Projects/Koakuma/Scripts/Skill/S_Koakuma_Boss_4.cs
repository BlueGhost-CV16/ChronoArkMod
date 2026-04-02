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
    /// 魔导「足下致猝裂隙打击」
    /// 优先攻击治疗位角色，如果队伍中不存在治疗位角色则对所有敌人施加2层“重伤”。
    /// </summary>
    public class S_Koakuma_Boss_4 : Skill_Extended, IP_TargetAI, IP_PlayerTurn
    {
        bool Debuff_Add = false;
        BattleChar Target_S;
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (Debuff_Add)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars_Vanish)
                {
                    battleChar.BuffAdd("B_Koakuma_Boss_4", this.BChar);
                    battleChar.BuffAdd("B_Koakuma_Boss_4", this.BChar);
                }
            }
        }
        public List<BattleChar> TargetAI(BattleEnemy MyBchar)
        {
            if (Target_S != null && !Target_S.IsDead)
            {
                if (Target_S.Info.GetData.Role.Key == GDEItemKeys.CharRole_Role_Support != Debuff_Add)
                {
                    return new List<BattleChar>
                    {
                        Target_S
                    };
                }
            }
            List<BattleChar> Chars_S = new List<BattleChar>();
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.Info.GetData.Role.Key == GDEItemKeys.CharRole_Role_Support)
                {
                    Chars_S.Add(battleChar);
                }
            }
            if (Chars_S.Count > 0)
            {
                Debuff_Add = false;
                Target_S = Chars_S.Random(this.BChar.GetRandomClass().Target);
                return new List<BattleChar>
                {
                    Target_S
                };
            }
            Debuff_Add = true;
            Target_S = BattleSystem.instance.AllyList.Random(this.BChar.GetRandomClass().Target);
            return new List<BattleChar>
            {
                Target_S
            };
        }
        public void Turn()
        {
            Target_S = null;
        }
    }
}