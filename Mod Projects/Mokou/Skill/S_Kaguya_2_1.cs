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
using Spine;
namespace Mokou
{
	/// <summary>
	/// 神宝「佛体的金刚石」
	/// 自机狙
	/// 优先攻击最后一个出手的技能的角色（露西除外），如果该技能不是攻击技能，命中率大幅降低。
	/// </summary>
    public class S_Kaguya_2_1 : S_Kaguya_Basic
    {
        //public bool MainBuffCheck()
        //{
        //    if (this.MainBuff == null)
        //    {
        //        this.MainBuff = (this.BChar.BuffReturn("B_Kaguya_Trace", false) as B_Kaguya_Trace);
        //    }
        //    return this.MainBuff != null;
        //}
        //public override void Init()
        //{
        //    base.Init();
        //    this.MainBuffCheck();
        //}
        //public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        //{
        //    if (this.MainBuffCheck() && this.MainBuff.Skill_isHeal)
        //    {
        //        //Debug.Log("使用不是攻击技能，命中率降低");
        //        
        //        skill_Extended.PlusSkillStat.hit = -50f;
        //        skill_Extended.CanMultyStack = false;
        //        SkillD.ExtendedAdd(skill_Extended);
        //    }
        //}
        //public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        //{
        //    if (this.MainBuffCheck() && this.MainBuff.Skill_isHeal)
        //    {
        //        //Debug.Log("使用不是攻击技能，命中率降低");
        //
        //        skill_Extended.PlusSkillStat.hit = -50f;
        //        skill_Extended.CanMultyStack = false;
        //        SkillD.ExtendedDelete(skill_Extended.Name);
        //    }
        //}
        //public List<BattleChar> TargetAI(BattleEnemy MyBchar)
        //{
        //    List<BattleChar> list = new List<BattleChar>();
        //    if (this.MainBuffCheck() && this.MainBuff.TagetChar != null)
        //    {
        //        list.Add(this.MainBuff.TagetChar);
        //    }
        //    return list;
        //}
        //public void TargetAIPreview(BattleEnemy MyBchar)
        //{
        //    if (this.MainBuffCheck() && this.MainBuff.TagetChar != null)
        //    {
        //        TargetSelects.OneTarget(this.MainBuff.TagetChar);
        //    }
        //}
        //public B_Kaguya_Trace MainBuff;
        //public Skill_Extended skill_Extended = new Skill_Extended();
    }
}