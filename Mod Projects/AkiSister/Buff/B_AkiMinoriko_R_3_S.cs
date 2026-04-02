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
	/// 金色传说
	/// 使用带有「番薯标记」的技能时，向随机友军施加1层[香气]（优先选择[香气]层数未满的友军）。
	/// </summary>
    public class B_AkiMinoriko_R_3_S : Buff, IP_Draw, IP_PlayerTurn//, IP_SkillUseHand_Team
    {
        public void SKillUseHand_Team(Skill skill)
        {
            if (EX_AkiMinoriko_P.PotatoCheck(skill))
            {
                EX_AkiMinoriko_P.DebuffAdd(this.BChar);
                //List<BattleChar> CharList = new List<BattleChar>();
                //CharList.AddRange(BattleSystem.instance.AllyList);
                //foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                //{
                //    if (battleChar.BuffFind("B_AkiMinoriko_P_S") && battleChar?.BuffReturn("B_AkiMinoriko_P_S")?.StackNum ==
                //      battleChar?.BuffReturn("B_AkiMinoriko_P_S")?.BuffData?.MaxStack)
                //    {
                //        CharList.Remove(battleChar);
                //    }
                //}
                //BattleChar MainChar = CharList.Count > 0 ? CharList.Random(this.BChar.GetRandomClass().Main) :
                //  BattleSystem.instance.AllyList.Random(this.BChar.GetRandomClass().Main);
                //MainChar?.BuffAdd("B_AkiMinoriko_P_S", this.BChar);

                //if (this.BChar.BuffFind("B_AkiMinoriko_P_S") && this.BChar?.BuffReturn("B_AkiMinoriko_P_S")?.StackNum ==
                //  this.BChar?.BuffReturn("B_AkiMinoriko_P_S")?.BuffData?.MaxStack)
                //{
                //    BattleChar battleChar = BattleSystem.instance.AllyList.Random(this.BChar.GetRandomClass().Main);
                //    battleChar.BuffAdd("B_AkiMinoriko_P_S", this.BChar);
                //}
                //else
                //{
                //    this.BChar.BuffAdd("B_AkiMinoriko_P_S", this.BChar);
                //}
            }
        }
        public IEnumerator Draw(Skill Drawskill, bool NotDraw)
        {
            if (!EX_AkiMinoriko_P.PotatoCheck(Drawskill) && !turn)
            {
                EX_AkiMinoriko_P.PotatoAdd(Drawskill);
                Drawskill.ExtendedAdd(new SE_AkiMinoriko_R_3());
                //EX_AkiMinoriko_P.FlowerAdd_Deck(this.BChar);
                turn = true;
            }
            yield return null;
        }
        public void Turn()
        {
            this.turn = false;
        }
        public bool turn = false;
    }
}