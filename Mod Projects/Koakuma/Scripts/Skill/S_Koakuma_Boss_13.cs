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
using System.Runtime.InteropServices;
using System.Web.UI;
namespace Koakuma
{
    /// <summary>
    /// 「紧急脱出！」
    /// 获得战斗的胜利（？），不会获得特殊奖励。
    /// </summary>
    public class S_Koakuma_Boss_13 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.CanUseStun = true;
        }
        public override bool Terms()
        {
            bool dead = true;
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.HP > 0)
                {
                    dead = false;
                    break;
                }
            }
            return base.Terms() && dead;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.instance.Reward.Clear();
            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_EquipPouch, 2));
            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookLucy_Rare));
            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Soul, 5));
            BattleSystem.instance.StartCoroutine(BattleSystem.instance.StepStartEndBattle(BattleSystem.BattleEndType.ClearBattle));
        }
    }
}