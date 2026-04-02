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
namespace CirnoAndDaiyousei
{
	/// <summary>
	/// 浓雾笼罩
	/// </summary>
    public class B_Daiyousei_T_1:Buff
    {
        //public override string DescExtended()
        //{
        //    if (base.Usestate_F != null)
        //    {
        //        return base.DescExtended().Replace("&a", base.Usestate_F.Info.Name).Replace("&b", ((int)(base.Usestate_F.Info.get_stat.reg * 0.39f)).ToString());
        //    }
        //    else
        //    {
        //        return base.DescExtended().Replace("&a", this.BChar.Info.Name).Replace("&b", ((int)(this.BChar.Info.get_stat.reg * 0.39f)).ToString());
        //    }
        //}
        public override void Init()
        {
            base.Init();
            this.PlusStat.hit = -20f;
            this.PlusStat.dod = 10f;
            this.PlusPerStat.Damage = -15;
        }
    }
}