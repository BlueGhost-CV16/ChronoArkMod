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
    /// 红魔「午夜小憩」
    /// 放逐指向的技能，抽取2个技能，使小恶魔获得2点魔力。
    /// 如果放逐了战斗开始时不在牌库中的技能，额外恢复2点法力值。
    /// </summary>
    public class S_Koakuma_Lucy_0 : Skill_Extended
    {
        public override void SkillTargetSingle(List<Skill> Targets)
        {
            base.SkillTargetSingle(Targets);
            Targets[0]?.Except_Koakuma();
            BattleSystem.instance.AllyTeam.Draw(2);
            BattleChar Koakuma = BattleSystem.instance.AllyTeam.AliveChars.Find((BattleChar a) => a.Info.KeyData == "Koakuma");
            Koakuma?.MagicPower_Change(2);
            if (Targets[0].IsCreatedInBattle)
            {
                BattleSystem.instance.AllyTeam.AP += 2;
                Koakuma?.MagicPower_Change(2);
            }
        }
    }
}