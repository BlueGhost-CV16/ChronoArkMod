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
namespace HoanMeirin
{
	/// <summary>
	/// 龙星-攻击！
	/// 下一个自身使用的攻击技能伤害量增加30%。
	/// 触发后解除。
	/// </summary>
    public class B_HoanMeirin_DragonStar_1_S:Buff
    {
        public override void Init()
        {
            base.Init();
            this.LucySkillExBuff = (BuffSkillExHand)Skill_Extended.DataToExtended("SE_HoanMeirin_DragonStar_1_S");
        }
        public override bool CanSkillBuffAdd(Skill AddedSkill, int Index)
        {
            return AddedSkill.Master == this.BChar && AddedSkill.IsDamage && AddedSkill.ExtendedFind<SE_HoanMeirin_DragonStar_1_S>() == null;
        }
    }
}