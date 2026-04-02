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
namespace Komachi
{
	/// <summary>
	/// 死价「Price of Life」
	/// 造成等于目标当前生命值的痛苦伤害，并获得等量的金币。
	/// </summary>
    public class S_Komachi_7 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            int num = Targets[0].HP;
            InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, Targets[0].Damage(this.BChar, num, false, true) * 10));
        }
    }
}