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
	/// 投钱「隔夜钱」
	/// 抽取2个技能。
	/// 消耗200金币，对指向的敌人造成20点伤害并获得20金币。（消耗的金币将于战斗结束时返还）
	/// </summary>
    public class S_Komachi_Lucy_1:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.instance.AllyTeam.Draw(2);
            if (PlayData.TSavedata._Gold >= 200)
            {
                PlayData.TSavedata._Gold -= 200;
                PassiveBase passiveBase = BattleSystem.instance.BattleExtended.Find((PassiveBase a) => a is BE_Lucy_CasinoDLC_1);
                if (passiveBase == null)
                {
                    passiveBase = new BE_Lucy_CasinoDLC_1();
                    BattleSystem.instance.BattleExtended.Add(passiveBase);
                }
                (passiveBase as BE_Lucy_CasinoDLC_1).gold_num += 200;
                Targets[0].Damage(this.BChar, 20, this.BChar.GetCri(Targets[0]));
                InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, 20));
            }
        }
    }
}