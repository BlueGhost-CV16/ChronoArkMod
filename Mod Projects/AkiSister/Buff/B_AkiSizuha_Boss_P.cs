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
    /// 寂寞与终焉的象征
    /// 每回合开始时，向牌库顶置入1张<color=#D1EEEE>「牧凋人的杏棠花」</color>。
    /// 每回合开始时，为手中最上面的技能添加<sprite name=\"AkiSister_B_AkiSizuha_P_S\"><color=#FF3030>「红叶标记」</color>（2回合后弃牌）。（若目标技能已附带<sprite name=\"AkiSister_B_AkiSizuha_P_S\"><color=#FF3030>「红叶标记」</color>则向下顺延）
    /// 当交换或丢弃带有<sprite name=\"AkiSister_B_AkiSizuha_P_S\"><color=#FF3030>「红叶标记」</color>的技能时，向随机友军施加1层<color=#FF3030>[秋意]</color>（若自身<color=#FF3030>[秋意]</color>未达到最大层数，优先选择自身）。
    /// </summary>
    public class B_AkiSizuha_Boss_P : Buff, IP_DrawNumChange, IP_BattleStart_UIOnBefore, IP_PlayerTurn//, IP_Discard//, IP_SkillUseHand_Team
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void DrawNumChange(int DrawNum, out int OutNum)
        {
            OutNum = DrawNum;
            //BattleChar battleChar = BattleSystem.instance.AllyList.Random(this.BChar.GetRandomClass().Main);
            //battleChar.MyTeam.Skills_Deck.Insert(0, Skill.TempSkill("S_AkiSizuha_Boss_P", battleChar, battleChar.MyTeam));
            EX_AkiSizuha_P.FlowerAdd_Deck(this.BChar, 1, true);
            if (BattleSystem.instance.TurnNum == 0)
            {
                return;
            }
            for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
            {
                if (BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind<SE_AkiSizuha_P>() == null)
                {
                    BattleSystem.instance.AllyTeam.Skills[i].ExtendedAdd("SE_AkiSizuha_P");
                    break;
                }
            }
        }
        public void BattleStartUIOnBefore(BattleSystem Ins)
        {
            if (SaveManager.Difficalty >= 2)
            {
                //BattleChar battleChar = BattleSystem.instance.AllyList.Random(this.BChar.GetRandomClass().Main);
                //battleChar.MyTeam.Skills_Deck.Insert(0, Skill.TempSkill("S_AkiSizuha_Boss_P", this.BChar));
                EX_AkiSizuha_P.FlowerAdd_Deck(this.BChar, 1, true);
            }
        }
        public void Turn()
        {
            if (BattleSystem.instance.TurnNum == 1)
            {
                for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
                {
                    if (BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind<SE_AkiSizuha_P>() == null)
                    {
                        BattleSystem.instance.AllyTeam.Skills[i].ExtendedAdd("SE_AkiSizuha_P");
                        break;
                    }
                }
                //EX_AkiSizuha_P.FlowerAdd_Deck(this.BChar, 1, true);
            }
        }
        //public void Discard(bool Click, Skill skill, bool HandFullWaste)
        //{
        //    //if (skill.ExtendedFind_DataName("SE_AkiSizuha_P") == null)
        //    //{
        //    //    return;
        //    //}
        //    //EX_AkiSizuha_P.BuffAdd(this.BChar);
        //}
    }
}