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
using BasicMethods;
namespace Koakuma
{
	/// <summary>
	/// 小恶魔-技能基类
	/// 
	/// 
	/// </summary>
    public class Skill_Extended_SelectBook : Skill_Extended
    {
        public override bool SkillTargetSelectExcept(Skill ExceptSkill)
        {
            return ExceptSkill == this.MySkill.OriginalSelectSkill || base.SkillTargetSelectExcept(ExceptSkill);
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            //Debug.Log("进入基类");
            //Debug.Log(this.MySkill != null);
            if (BattleSystem.instance != null && this.MySkill.OriginalSelectSkill != null)
            {
                foreach (Skill_Extended skill_Extended in this.MySkill.OriginalSelectSkill.AllExtendeds)
                {
                    if (skill_Extended is Skill_Extended_MagicBook book)
                    {
                        this.MagicBook = book;
                        if (this.MagicBook.Koakuma_Readed)
                        {
                            this.Koakuma_Named = true;
                        }
                        break;
                    }
                }
            }
            if (Koakuma_Named)
            {
                BattleSystem.DelayInputAfter(BattleSystem.instance.AllyTeam._Draw());
            }
        }
        //public void _KoakumaReaded()
        //{
        //    Koakuma_Readed = true;
        //    this.SkillParticleOn();
        //    this.KoakumaReaded();
        //}
        //public virtual void KoakumaReaded()
        //{
        //}
        public Skill_Extended_MagicBook MagicBook;
        public bool Koakuma_Named = false;
    }
}