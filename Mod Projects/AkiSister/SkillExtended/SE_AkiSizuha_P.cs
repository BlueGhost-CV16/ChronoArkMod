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
	/// 红叶标记
	/// </summary>
    public class SE_AkiSizuha_P : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.MySkill.AutoDelete = 2;
            if (BattleSystem.instance != null && this.MySkill.MySkill.KeyID == "S_AkiMinoriko_P")
            {
                EX_AkiSizuha_P.DebuffAdd(this.BChar);
                //List<BattleChar> CharList = new List<BattleChar>();
                //CharList.AddRange(BattleSystem.instance.EnemyList);
                //foreach (BattleChar battleChar in BattleSystem.instance.EnemyList)
                //{
                //    if (battleChar.BuffFind("B_AkiMinoriko_P_T") && battleChar?.BuffReturn("B_AkiMinoriko_P_T")?.StackNum ==
                //      battleChar?.BuffReturn("B_AkiMinoriko_P_T")?.BuffData?.MaxStack)
                //    {
                //        CharList.Remove(battleChar);
                //    }
                //}
                //BattleChar MainChar = CharList.Count > 0 ? CharList.Random(this.BChar.GetRandomClass().Main) :
                //  BattleSystem.instance.EnemyList.Random(this.BChar.GetRandomClass().Main);
                //MainChar?.BuffAdd("B_AkiMinoriko_P_T", this.BChar);
            }
        }
    }
}