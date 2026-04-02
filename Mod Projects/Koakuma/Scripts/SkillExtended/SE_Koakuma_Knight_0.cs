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
	/// 「谜之魔法书」
	/// 生成1本随机的魔法书。
	/// 解读：放逐该技能，随机展示3本魔法书，选择其中1本生成。
	/// </summary>
    public class SE_Koakuma_Knight_0 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar BattleChar in BattleSystem.instance.AllyList)
            {
                if (BattleChar.Info.KeyData == "Koakuma_Knight")
                {
                    BattleChar.MagicPower_Change(this.MySkill.UsedApNum * 2);
                }
            }
        }
    }
}