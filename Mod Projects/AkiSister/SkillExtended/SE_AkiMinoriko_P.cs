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
	/// 番薯标记
	/// </summary>
    public class SE_AkiMinoriko_P : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.MySkill.AutoDelete = 2;
            if (BattleSystem.instance != null && this.MySkill.MySkill.KeyID == "S_AkiSizuha_P")
            {
                EX_AkiMinoriko_P.DebuffAdd(this.BChar);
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
            }
        }
    }
}