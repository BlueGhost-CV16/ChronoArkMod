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
namespace AkiSister
{
	/// <summary>
	/// 烧芋「Sweet Potato Room」
	/// 无法使用。
	/// 「番薯共鸣」：可以使用。
	/// 恢复体力极限。
	/// </summary>
    public class S_AkiMinoriko_9 : Skill_Extended_Aki
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override bool Terms()
        {
            return EX_AkiMinoriko_P.PotatoCheck(this.MySkill);
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar b in Targets)
            {
                if (b != null && !b.IsDead && b.HP < b.Recovery)
                {
                    b.Heal(this.BChar, b.Recovery - b.HP, false);
                }
            }
        }
    }
}