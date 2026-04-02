using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using DarkTonic.MasterAudio;
using ChronoArkMod;
using ChronoArkMod.Plugin;
namespace AkiSister
{
    /// <summary>
    /// 秋静叶
    /// Passive:
    /// 每回合开始时，向牌库顶置入1张「牧凋人的杏棠花」。
    /// 每回合开始时，给手中最上面的技能添加「红叶标记」（2回合后弃牌）。（若目标技能已附带「红叶标记」则向下顺延）
    /// 当交换或丢弃带有「红叶标记」的技能时，向随机敌人施加1层[凋零]（优先选择[凋零]层数未满的敌人）。
    /// </summary>
    public class P_AkiSizuha : Passive_Char, IP_PlayerTurn, IP_DrawNumChange, IP_Discard, IP_SkillUseHand_Team, IP_LevelUp//, IP_TurnEnd, IP_BattleStart_Ones
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void DrawNumChange(int DrawNum, out int OutNum)
        {
            OutNum = DrawNum;
            this.BChar.MyTeam.Skills_Deck.Insert(0, Skill.TempSkill("S_AkiSizuha_P", this.BChar, this.BChar.MyTeam));
            BattleSystem.instance.AllyTeam.WaitCount++;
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
            //foreach (Skill MainSkill in BattleSystem.instance.AllyTeam.Skills)
            //{
            //    if (!EX_AkiSizuha_P.LeafCheck(MainSkill))
            //    {
            //        EX_AkiSizuha_P.LeafAdd(MainSkill);
            //        break;
            //    }
            //}
            //EX_AkiSizuha_P.FlowerAdd_Deck(this.BChar);
            //Skill skill = ;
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
                        return;
                    }
                }
            }
        }
        public void Discard(bool Click, Skill skill, bool HandFullWaste)
        {
            if (skill.ExtendedFind<SE_AkiSizuha_P>() == null)
            {
                return;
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
            if (this.BChar.BuffFind("B_AkiSizuha_P_S") && this.BChar.BuffReturn("B_AkiSizuha_P_S").StackNum >=
                  this.BChar.BuffReturn("B_AkiSizuha_P_S").BuffData.MaxStack)
            {
                //BattleChar battleChar = ;
                BattleSystem.instance.AllyList.Random(this.BChar.GetRandomClass().Main).BuffAdd("B_AkiSizuha_P_S", this.BChar);
            }
            else
            {
                this.BChar.BuffAdd("B_AkiSizuha_P_S", this.BChar);
            }
        }
        public void SKillUseHand_Team(Skill skill)
        {
            if (skill.ExtendedFind<SE_AkiSizuha_P>() != null)
            {
                this.BChar.BuffAdd("B_AkiSizuha_P_0_S", this.BChar);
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
                InventoryManager.Reward(ItemBase.GetItem(ModItemKeys.Item_Equip_AkiSizuha_Flowers));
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