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
namespace Koakuma
{
    /// <summary>
    /// 无名的恶魔
    /// 阅读后，如果选择放回牌库的技能费用为0且附带放逐，可以选择改为将其释放。
    /// </summary>
    public class B_Koakuma_R_0 : Buff, IP_Collect_After_Koakuma
    {
        public void Collect()
        {
            //BattleSystem.DelayInput(CustomMethods.Read());
        }
    }
}