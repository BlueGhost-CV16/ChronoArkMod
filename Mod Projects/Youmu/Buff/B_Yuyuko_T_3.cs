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
namespace Youmu
{
	/// <summary>
	/// 无寿之梦-伤害统计
	/// </summary>
    public class B_Yuyuko_T_3:Buff, IP_DamageTakeFinalOnlyHP
    {
        public int dmg_Count = 0;
        public int dmg_Need = 0;
        public override void Init()
        {
            base.Init();
            this.dmg_Count = 0;
            this.dmg_Need = (int)(this.BChar.Info.get_stat.maxhp * 0.3f);
        }
        public void DamakeTakeFinal(BattleChar User, int Dmg, bool Cri, bool Pain, ref bool resist)
        {
            dmg_Count += Dmg;
            if (dmg_Count >= dmg_Need)
            {
                if (this.Usestate_F.BuffFind("B_Yuyuko_S_3"))
                {
                    this.Usestate_F?.BuffRemove("B_Yuyuko_S_3");
                }
                this.SelfDestroy();
            }
        }
    }
}