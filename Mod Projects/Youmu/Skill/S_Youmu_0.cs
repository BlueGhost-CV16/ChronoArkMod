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
	/// 肘击
	/// 作为固定能力时费用-1。
	/// 消耗符卡层数时，从弃牌堆、抽牌堆将这张卡加入手牌。
	/// </summary>
    public class S_Youmu_0:Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            //this.PlusStat.PlusFixedMPUse = -1;
        }
        public int Fixed_count = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.Fixed_count += 1;
            if (this.Fixed_count >= 12 && BattleSystem.instance != null) 
            {
                this.Fixed_count = 0;
                if (this.MySkill.BasicSkill)
                {
                    this.MySkill.APChange = -1;
                }
            }
        }
    }
}