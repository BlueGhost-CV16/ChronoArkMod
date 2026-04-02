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
    /// 使魔「小恶魔的支援」
    /// 魔力3：额外给予指向的目标3层小恶魔的支援。
    /// </summary>
    public class S_Koakuma_5 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar.MagicPower_Change(-1))
            {
                BattleSystem.DelayInput(Del(Targets[0]));
            }
        }
        IEnumerator Del(BattleChar MainChar)
        {
            MainChar.BuffAdd("B_Koakuma_5", this.BChar);
            MainChar.BuffAdd("B_Koakuma_5", this.BChar);
            //MainChar.BuffAdd("B_Koakuma_5", this.BChar);
            yield return new WaitForFixedUpdate();
        }
    }
}