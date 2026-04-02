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
	/// 「丰裕与收成的象征」
	/// 每回合开始时，向牌库底置入1张<color=#D1EEEE>「悲秋·收实者的梨樱草」</color>。
	/// 每回合开始时，为手中最下面的技能添加<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>（2回合后弃牌）。（若目标技能已附带<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>则向上顺延）
	/// 当交换或丢弃带有<sprite name="AkiSister_B_AkiMinoriko_P_S"><color=#FFA500>「番薯标记」</color>的技能时，向随机友军施加1层<color=#FFA500>[香气]</color>（优先选择<color=#FFA500>[香气]</color>层数未满的友军）。
	/// </summary>
    public class B_AkiMinoriko_Boss_P : Buff, IP_DrawNumChange, IP_BattleStart_UIOnBefore, IP_PlayerTurn//, IP_Discard//, IP_SkillUseHand_Team
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void DrawNumChange(int DrawNum, out int OutNum)
        {
            OutNum = DrawNum;
            EX_AkiMinoriko_P.FlowerAdd_Deck(this.BChar, 1, true);
            if (BattleSystem.instance.TurnNum == 0)
            {
                return;
            }
            for (int i = BattleSystem.instance.AllyTeam.Skills.Count - 1; i >= 0; i--)
            {
                if (BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind<SE_AkiMinoriko_P>() == null)
                {
                    BattleSystem.instance.AllyTeam.Skills[i].ExtendedAdd("SE_AkiMinoriko_P");
                    break;
                }
            }
        }
        public void BattleStartUIOnBefore(BattleSystem Ins)
        {
            if (SaveManager.Difficalty >= 2)
            {
                EX_AkiMinoriko_P.FlowerAdd_Deck(this.BChar, 1, true);
            }
        }
        public void Turn()
        {
            if (BattleSystem.instance.TurnNum == 1)
            {
                for (int i = BattleSystem.instance.AllyTeam.Skills.Count - 1; i >= 0; i--)
                {
                    if (BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind<SE_AkiMinoriko_P>() == null)
                    {
                        BattleSystem.instance.AllyTeam.Skills[i].ExtendedAdd("SE_AkiMinoriko_P");
                        break;
                    }
                }
                //EX_AkiMinoriko_P.FlowerAdd_Deck(this.BChar, 1, true);
            }
        }
        //public void Discard(bool Click, Skill skill, bool HandFullWaste)
        //{
        //    //if (skill.ExtendedFind_DataName("SE_AkiMinoriko_P") == null)
        //    //{
        //    //    return;
        //    //}
        //    //EX_AkiMinoriko_P.BuffAdd(this.BChar);
        //}
    }
}