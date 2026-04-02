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
    /// 使用带有「红叶标记」的技能时，给予自身1层[秋意]。
    /// </summary>
    public class B_AkiSizuha_R_3_S : Buff, IP_Draw, IP_PlayerTurn//, IP_SkillUseHand_Team
    {
        //public void SKillUseHand_Team(Skill skill)
        //{
        //    if (EX_AkiSizuha_P.LeafCheck(skill))
        //    {
        //        EX_AkiSizuha_P.DebuffAdd(this.BChar);
        //        //if (this.BChar.BuffFind("B_AkiSizuha_P_S") && this.BChar?.BuffReturn("B_AkiSizuha_P_S")?.StackNum ==
        //        //  this.BChar?.BuffReturn("B_AkiSizuha_P_S")?.BuffData?.MaxStack)
        //        //{
        //        //    BattleChar battleChar = BattleSystem.instance.AllyList.Random(this.BChar.GetRandomClass().Main);
        //        //    battleChar.BuffAdd("B_AkiSizuha_P_S", this.BChar);
        //        //}
        //        //else
        //        //{
        //        //    this.BChar.BuffAdd("B_AkiSizuha_P_S", this.BChar);
        //        //}
        //    }
        //}
        public IEnumerator Draw(Skill Drawskill, bool NotDraw)
        {
            if (!EX_AkiSizuha_P.LeafCheck(Drawskill) && !turn)
            {
                EX_AkiSizuha_P.LeafAdd(Drawskill);
                Drawskill.ExtendedAdd(new SE_AkiSizuha_R_3());
                //EX_AkiSizuha_P.FlowerAdd_Deck(this.BChar);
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