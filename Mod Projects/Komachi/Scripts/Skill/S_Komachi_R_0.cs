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
using DG.Tweening.CustomPlugins;
namespace Komachi
{
	/// <summary>
	/// 换命「不惜身命，可惜身命」
	/// 无法使用。
	/// 距离0-4：可以使用。
	/// 交换自身与敌人的生命值百分比。
	/// </summary>
    public class S_Komachi_R_0 : Skill_Extended_Komachi
    {
        public override void Init()
        {
            base.Init();
            base.Distance_Left = 0;
            base.Distance_Right = 4;
            base.Distance_Named = false;
        }
        public override bool Terms()
        {
            return base.Distance_Changed;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            double HP_self = this.BChar.HP / this.BChar.GetStat.maxhp;
            double HP_enemy = Targets[0].HP / Targets[0].GetStat.maxhp;
            this.BChar.Recovery = this.BChar.GetStat.maxhp;
            this.BChar.HP = (int)(this.BChar.GetStat.maxhp * HP_enemy);
            foreach (BattleChar b in Targets)
            {
                b.HP = (int)(b.GetStat.maxhp * HP_self);
            }
        }
    }
}