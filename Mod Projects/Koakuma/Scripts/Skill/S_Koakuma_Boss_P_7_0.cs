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
    /// 「萤石的怠惰现象」
    /// 立刻结束当前回合。
    /// </summary>
    public class S_Koakuma_Boss_P_7_0 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            for (int i = 0; i < Targets.Count; i++)
            {
                if (Targets[i].Info.Ally && Targets[i].Recovery <= Targets[i].HP)
                {
                    Targets.Remove(Targets[i]);
                    i--;
                }
            }
            //foreach (BattleChar battleChar in Targets)
            //{
            //}
            if (!BattleSystem.instance.CantTurnEnd && !BattleSystem.instance.NowEndedTurn)
            {
                BattleSystem.DelayDialogueInput(BattleSystem.instance.ForceTurnEnd());
            }
        }
    }
}