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
    /// 碑鸣「天琴座镇魂曲」
    /// 放逐目标技能，召唤 1 个「亡灵之书」，并使其以倒计时 2 释放同名技能。
    /// </summary>
    public class S_Koakuma_Knight_P_Music_1 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillTargetSingle(List<Skill> Targets)
        {
            base.SkillTargetSingle(Targets);
            Targets[0]?.Except_Koakuma();
            BattleChar Ghostbook = AllySummon.NewGhostBook(this.BChar);
            Skill skill = Targets[0].CloneSkill(true, Ghostbook, null, true);
            skill.Counting = 2;
            BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(Ghostbook, skill, Quick: true, UseButton: false));
        }
        //public IEnumerator Del(Skill Targets)
        //{
        //    yield return new WaitForSecondsRealtime(0.5f);
        //    yield return ;
        //}
        //public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        //{
        //    base.SkillUseSingle(SkillD, Targets);
        //    bool magic = this.BChar.MagicPower_Change(-4);
        //    foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
        //    {
        //        this.BChar.MyTeam.BasicSkillRefill(battleChar, battleChar.BattleBasicskillRefill);
        //        this.BChar.MyTeam.BasicSkillRefill(battleChar, battleChar.BattleBasicskillRefill);
        //        if (magic)
        //        {
        //            battleChar.BuffAdd("B_Koakuma_Knight_1", this.BChar);
        //        }
        //    }
        //}
    }
}