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
    /// 「牧凋人的杏棠花」
    /// 抽取1个技能。
    /// 回合结束时，如果该技能在手中，向随机友军施加1层[秋意]。
    /// </summary>
    public class S_AkiSizuha_P : Skill_Extended_Aki, IP_TurnEnd
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.instance.AllyTeam.Draw(1);
        }
        public void TurnEnd()
        {
            if (EX_AkiMinoriko_P.PotatoCheck(this.MySkill))
            {
                this.MySkill?.Delete();
                BattleSystem.instance.AllyTeam.Draw(1);
            }
            else
            {
                EX_AkiSizuha_P.DebuffAdd(this.BChar);
            }
            //List<BattleChar> CharList = new List<BattleChar>();
            //CharList.AddRange(BattleSystem.instance.EnemyList);
            //foreach (BattleChar battleChar in BattleSystem.instance.EnemyList)
            //{
            //    if (battleChar.BuffFind("B_AkiSizuha_P_T") && battleChar?.BuffReturn("B_AkiSizuha_P_T")?.StackNum ==
            //      battleChar?.BuffReturn("B_AkiSizuha_P_T")?.BuffData?.MaxStack)
            //    {
            //        CharList.Remove(battleChar);
            //    }
            //}
            //BattleChar MainChar = CharList.Count > 0 ? CharList.Random(this.BChar.GetRandomClass().Main) :
            //  BattleSystem.instance.EnemyList.Random(this.BChar.GetRandomClass().Main);
            //MainChar?.BuffAdd("B_AkiSizuha_P_T", this.BChar);
            //if (this.BChar.BuffFind("B_AkiSizuha_P_S") && this.BChar?.BuffReturn("B_AkiSizuha_P_S")?.StackNum ==
            //      this.BChar?.BuffReturn("B_AkiSizuha_P_S")?.BuffData?.MaxStack)
            //{
            //    BattleChar battleChar = BattleSystem.instance.AllyList.Random(this.BChar.GetRandomClass().Main);
            //    battleChar.BuffAdd("B_AkiSizuha_P_S", this.BChar);
            //}
            //else
            //{
            //    this.BChar.BuffAdd("B_AkiSizuha_P_S", this.BChar);
            //}
        }
        public override void DiscardSingle(bool Click)
        {
            base.DiscardSingle(Click);
            if (Click)
            {
                BattleSystem.instance.AllyTeam.Draw(1);
            }
        }
    }
}