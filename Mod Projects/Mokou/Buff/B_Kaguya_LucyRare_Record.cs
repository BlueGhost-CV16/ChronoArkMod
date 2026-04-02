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
namespace Mokou
{
	/// <summary>
	/// 「永夜归返」记录
	/// </summary>
    public class B_Kaguya_LucyRare_Record:Buff
    {
        public override void Init()
        {
            base.Init();
            //Record_AP = (int)(BattleSystem.instance?.AllyTeam.AP);
            //foreach (BattleChar battleChar in BattleSystem.instance?.AllyTeam.Chars)
            //{
            //    if (!battleChar.IsLucyNoC)
            //    {
            //        //Debug.Log("记录一次对应角色");
            //        List<string> Ally = new List<string>
            //        {
            //            battleChar?.Info.KeyData,
            //            battleChar?.Recovery.ToString(),
            //            battleChar?.HP.ToString()
            //        };
            //        if (battleChar.IsDead)
            //        {
            //            Ally?.Add("Dead");
            //        }
            //        else
            //        {
            //            Ally?.Add("Alive");
            //        }
            //        if ((battleChar as BattleAlly).UI.gameObject.activeSelf)
            //        {
            //            Ally?.Add("UI_ON");
            //        }
            //        else
            //        {
            //            Ally?.Add("UI_OFF");
            //        }
            //        Record_Ally?.Add(Ally);
            //        List<Buff> buff = new List<Buff>();
            //        List<int> HP = new List<int>();
            //        foreach (Buff b in battleChar?.GetBuffs(BattleChar.GETBUFFTYPE.BUFF, false, false))
            //        {
            //            if (!b.IsHide && !b.BuffData.Cantdisable)
            //            {
            //                for (int i = 0; i < b.StackNum; i++)
            //                {
            //                    buff?.Add(b);
            //                }
            //                if (b?.BarrierHP != 0)
            //                {
            //                    HP?.Add(b.BarrierHP);
            //                }
            //                else
            //                {
            //                    HP?.Add(0);
            //                }
            //            }
            //        }
            //        Record_Buff?.Add(buff);
            //        Record_Buff_HP?.Add(HP);
            //        List<Buff> debuff = new List<Buff>();
            //        foreach (Buff b in battleChar?.GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, false, false))
            //        {
            //            if (b?.IsHide == false && b?.BuffData.Cantdisable == false && b?.BuffData.LifeTime != 0)
            //            {
            //                for (int i = 0; i < b?.StackNum; i++)
            //                {
            //                    debuff?.Add(b);
            //                }
            //            }
            //        }
            //        Record_Debuff?.Add(debuff);
            //    }
            //}
            //Debug.Log(Record_Ally.Count);
        }
        public int Record_AP = 0;
        public List<List<string>> Record_Ally = new List<List<string>>();
        public List<List<Buff>> Record_Buff = new List<List<Buff>>();
        public List<List<int>> Record_Buff_HP = new List<List<int>>();
        public List<List<Buff>> Record_Debuff = new List<List<Buff>>();
    }
}