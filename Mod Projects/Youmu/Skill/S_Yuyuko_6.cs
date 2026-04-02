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
	/// 幽蝶「Ghost Spot　- 樱花 -」
	/// 如果仍处于防御形态，进入进攻形态并恢复全部体力值。
	/// 召唤2个幽灵。
	/// </summary>
    public class S_Yuyuko_6:Skill_Extended
    {
        public bool MainPCheck()
        {
            if (this._MainP == null)
            {
                this._MainP = (this.BChar.BuffReturn("B_Yuyuko_P", false) as B_Yuyuko_P);
            }
            return this._MainP != null;
        }
        public override void Init()
        {
            base.Init();
            this.MainPCheck();
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            this.MainPCheck();
            BattleSystem.DelayInput(EX_ability_Youmu.CreateNewGhost());
            if (BattleEvent_Yuyuko.LunaticMode)
            {
                BattleSystem.DelayInput(EX_ability_Youmu.CreateNewGhost());
            }
        }
        public B_Yuyuko_P _MainP;
    }
}