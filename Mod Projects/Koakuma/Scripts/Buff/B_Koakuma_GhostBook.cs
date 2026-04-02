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
	/// 亡灵之书
	/// 下一个使用的技能伤害量、恢复量增加35%。
	/// </summary>
    public class B_Koakuma_GhostBook : Buff
    {
        public override void Init()
        {
            base.Init();
            this.LucySkillExBuff = (BuffSkillExHand)Skill_Extended.DataToExtended("Ex_Koakuma_GhostBook");
        }
        public override bool CanSkillBuffAdd(Skill AddedSkill, int Index)
        {
            return (AddedSkill.IsDamage || AddedSkill.IsHeal) && AddedSkill.Master == this.BChar && AddedSkill.ExtendedFind<Ex_Koakuma_GhostBook>() == null;
        }
    }
}