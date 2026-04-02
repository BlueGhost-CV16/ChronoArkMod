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
	/// 「五谷丰穰波」
	/// 抽取2个技能，并为其添加「番薯标记」。
	/// 如果抽取的技能已经拥有了「番薯标记」，将其丢弃并再次抽取技能（最多重复2次）。
	/// </summary>
    public class S_AkiMinoriko_Lucy1 : Skill_Extended_Aki
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            del_count = 0;
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.instance.AllyTeam.Draw(this.Drawinput);
            BattleSystem.instance.AllyTeam.Draw(this.Drawinput);
        }
        public void Drawinput(Skill skill)
        {
            if (EX_AkiMinoriko_P.PotatoCheck(skill) && del_count < 2)
            {
                del_count++;
                BattleSystem.instance.AllyTeam.Draw(this.Drawinput);
                skill?.Delete();
            }
            else
            {
                EX_AkiMinoriko_P.PotatoAdd(skill);
            }
        }
        private int del_count = 0;
    }
}