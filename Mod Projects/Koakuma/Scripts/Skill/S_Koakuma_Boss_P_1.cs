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
    /// 「红宝石的天作之合」
    /// 同时对小恶魔剑士释放。
    /// </summary>
    public class S_Koakuma_Boss_P_1 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar b in BattleSystem.instance.EnemyList)
            {
                if (b.Info.KeyData == "Koakuma_Boss" && !Targets.Contains(b))
                {
                    Targets.Add(b);
                    break;
                }
            }
            //foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills_Deck)
            //{
            //    if (skill.MySkill.KeyID == "S_Koakuma_P_0")
            //    {
            //        break;
            //    }
            //}
        }
    }
}