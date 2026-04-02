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
    /// 红魔「悲怆第∅乐章」
    /// 每指向 1 个「亡灵之书」，恢复 1 点法力值。
    /// </summary>
    public class S_Koakuma_Knight_P_Music_4 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            List<BattleChar> battleChars = Targets;
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.Info.KeyData == "Koakuma_GhostBook_Ally" && !battleChars.Contains(battleChar))
                {
                    Targets.Add(battleChar);
                }
            }
        }
    }
}