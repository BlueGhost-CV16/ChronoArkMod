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
    /// 恶意「Trick or Treat」
    /// 进行1次阅读。
    /// 如果选择的技能的拥有者不是小恶魔，给予技能的拥有者1层小恶魔的支援和相当于小恶魔30%治疗力的痛苦伤害。
    /// 如果选择的技能的拥有者是小恶魔，获得1点魔力并额外进行1次无特殊效果的阅读。
    /// </summary>
    public class S_Koakuma_6 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            CustomMethods.Read_Again(Read_Again);
        }
        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", ((int)(this.BChar.GetStat.reg * 0.3)).ToString());
        }
        void Read_Again(Skill skill)
        {
            if (skill.Master == this.BChar)
            {
                this.BChar.MagicPower_Change(1);
                BattleSystem.DelayInputAfter(CustomMethods.MagicBook_Collect(this.BChar));
            }
            else
            {
                this.BChar.Damage(this.BChar, (int)(this.BChar.GetStat.reg * 0.3), false, true);
                CustomMethods.Read_Again();
                //BattleSystem.DelayInputAfter(CustomMethods.Read_Again());
            }
        }
    }
}