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
    /// 叶符「金秋之地」
    /// 无法使用。
    /// 「红叶共鸣」：可以使用。
    /// </summary>
    public class S_AkiSizuha_7 : Skill_Extended_Aki
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (EX_AkiSizuha_P.LeafCheck(this.MySkill))
            {
                foreach (BattleChar BattleChar in Targets)
                {
                    if (BattleChar != this.BChar)
                    {
                        BattleChar.BuffAdd("B_AkiSizuha_4_S", this.BChar);
                    }
                    else
                    {
                        BattleChar.BuffAdd(GDEItemKeys.Buff_B_CamouflageCloak, this.BChar);
                    }
                }
            }
            else
            {
                foreach (BattleChar BattleChar in Targets)
                {
                    if (BattleChar != this.BChar)
                    {
                        BattleChar.BuffAdd("B_AkiSizuha_4_S", this.BChar, RemainTime: 2);
                    }
                }
            }
        }
        //public override bool Terms()
        //{
        //    return EX_AkiSizuha_P.LeafCheck(this.MySkill);
        //}
    }
}