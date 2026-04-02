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
	/// 樱符「完全墨染的樱花 -开花-」
	/// 释放时消灭场上所有的幽灵，每消灭1个该技能的倍率提升30%并对所有敌人造成30%攻击力的痛苦伤害。
	/// </summary>
    public class S_Yuyuko_11:Skill_Extended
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
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar BattleChar in BattleSystem.instance.EnemyList)
            {
                if (BattleChar.Info.KeyData == "Enemy_Yuyuko_Ghost")
                {
                    this.MySkill.MySkill.Effect_Target.DMG_Per += 30;
                    foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                    {
                        battleChar.Damage(this.BChar, (int)(this.BChar.Info.get_stat.atk * 0.3), false, true);
                    }
                    BattleChar.Dead();
                }
            }
            //if (_MainP.Phase == 2)
            //{
            //    _MainP.Phase = 3;
            //    _MainP.PhaseEnd = false;
            //}
        }
        public B_Yuyuko_P _MainP;
    }
}