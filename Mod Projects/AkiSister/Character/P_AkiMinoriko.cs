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
	/// 秋穰子
	/// Passive:
	/// 每回合开始时，向牌库底置入1张「收实者的梨樱草」。
	/// 每回合开始时，给手中最下面的技能添加「番薯标记」（2回合后弃牌）。（若目标技能已附带「番薯标记」则向上顺延）
	/// 当交换或丢弃带有「番薯标记」的技能时，向随机友军施加1层[香气]（优先选择[香气]层数未满的友军）。
	/// </summary>
    public class P_AkiMinoriko : Passive_Char, IP_PlayerTurn, IP_DrawNumChange, IP_Discard, IP_SkillUseHand_Team, IP_LevelUp//, IP_TurnEnd
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void DrawNumChange(int DrawNum, out int OutNum)
        {
            OutNum = DrawNum;
            this.BChar.MyTeam.Skills_Deck.Insert(this.BChar.MyTeam.Skills_Deck.Count, Skill.TempSkill("S_AkiMinoriko_P", this.BChar, this.BChar.MyTeam));
            BattleSystem.instance.AllyTeam.WaitCount++;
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
            //for (int i = BattleSystem.instance.AllyTeam.Skills.Count - 1; i >= 0; i--)
            //{
            //    if (!EX_AkiMinoriko_P.PotatoCheck(BattleSystem.instance.AllyTeam.Skills[i]))
            //    {
            //        EX_AkiMinoriko_P.PotatoAdd(BattleSystem.instance.AllyTeam.Skills[i]);
            //        break;
            //    }
            //}
            //EX_AkiMinoriko_P.FlowerAdd_Deck(this.BChar);
            //Skill skill = ;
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
                        return;
                    }
                }
            }
        }
        public void Discard(bool Click, Skill skill, bool HandFullWaste)
        {
            if (skill.ExtendedFind<SE_AkiMinoriko_P>() == null)
            {
                return;
            }
            List<BattleChar> CharList = new List<BattleChar>();
            CharList.AddRange(BattleSystem.instance.AllyList);
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.BuffFind("B_AkiMinoriko_P_S") && battleChar.BuffReturn("B_AkiMinoriko_P_S").StackNum >=
                  battleChar.BuffReturn("B_AkiMinoriko_P_S").BuffData.MaxStack)
                {
                    CharList.Remove(battleChar);
                }
            }
            BattleChar MainChar = CharList.Count > 0 ? CharList.Random(this.BChar.GetRandomClass().Main) :
              BattleSystem.instance.AllyList.Random(this.BChar.GetRandomClass().Main);
            MainChar?.BuffAdd("B_AkiMinoriko_P_S", this.BChar);
            //if (this.BChar.BuffFind("B_AkiMinoriko_P_S") && this.BChar?.BuffReturn("B_AkiMinoriko_P_S")?.StackNum ==
            //      this.BChar?.BuffReturn("B_AkiMinoriko_P_S")?.BuffData?.MaxStack)
            //{
            //    BattleChar battleChar = BattleSystem.instance.AllyList.Random(this.BChar.GetRandomClass().Main);
            //    battleChar.BuffAdd("B_AkiMinoriko_P_S", this.BChar);
            //}
            //else
            //{
            //    this.BChar.BuffAdd("B_AkiMinoriko_P_S", this.BChar);
            //}
        }
        public void SKillUseHand_Team(Skill skill)
        {
            if (skill.ExtendedFind<SE_AkiMinoriko_P>() != null)
            {
                this.BChar.BuffAdd("B_AkiMinoriko_P_0_S", this.BChar);
                //if (this.PassiveCount < this.BChar.Info.LV)
                //{
                //    BattleSystem.instance.AllyTeam.WaitCount++;
                //    this.PassiveCount++;
                //}
            }
        }
        public void LevelUp()
        {
            FieldSystem.DelayInput(this.Delay());
        }
        public IEnumerator Delay()
        {
            if (!Flower && this.MyChar.LV >= 5)
            {
                Flower = true;
                InventoryManager.Reward(ItemBase.GetItem(ModItemKeys.Item_Equip_AkiMinoriko_Flowers));
            }
            yield return null;
            yield break;
        }
        //public void TurnEnd()
        //{
        //    this.PassiveCount = 0;
        //}
        //public int PassiveCount = 0;
        bool Flower;
    }
}