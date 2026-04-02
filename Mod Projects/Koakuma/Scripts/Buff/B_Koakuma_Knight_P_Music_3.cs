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
    /// 谦卑
    /// 放逐牌库中的技能每被移除1张，获得1点魔力。
    /// 当前魔力：&a。
    /// </summary>
    public class B_Koakuma_Knight_P_Music_3 : Buff, IP_TurnEnd
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusPerStat.Damage = -20;
            this.PlusStat.hit = -20f;
            this.PlusStat.dod = 10f;
        }
        public void TurnEnd()
        {
            if (this.BChar.Info.Ally)
            {
                this.SelfDestroy();
            }
        }
    }
}