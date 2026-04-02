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
namespace HoanMeirin
{
    /// <summary>
    /// 星气「星脉地转」
    /// 该技能可以在无法行动状态下使用。使用时如果处于沉睡状态，解除沉睡。
    /// 蓄势：使目标身上所有可堆叠的增益效果增加1层。
    /// </summary>
    public class S_HoanMeirin_6 : Skill_Extended_HoanMeirin//, IP_SkillUse_Target
    {
        //private BattleChar Target;
        public override void Init()
        {
            base.Init();
            //this.CanUseStun = true;
            //Target = this.BChar;
        }
        //public override bool Terms()
        //{
        //    return (this.BChar.BuffFind("B_HoanMeirin_P") || base.HoanMeirin_Charged);
        //}
        //public override string DescExtended(string desc)
        //{
        //    return base.DescExtended(desc).Replace("&a",  ((int)(this.BChar.Info.get_stat.atk * 0.3f)).ToString());
        //}
        //public override void SkillTargetSingle(List<Skill> Targets)
        //{
        //    //bool Meirin_skill = false;
        //    BattleSystem.DelayInput(CustomMethods.I_SkillBackToDeck(Targets[0]));
        //    if (Targets[0].Master == this.BChar)
        //    {
        //        this.BChar.BuffReturn("B_HoanMeirin_P")?.SelfDestroy();
        //    }
        //    this.Del();
        //    //this.BChar.MyTeam.CharacterDraw(this.BChar);
        //}
        //private void Del()
        //{
        //    List<Skill> list = new List<Skill>();
        //    for (int i = 0; i < BattleSystem.instance.AllyList.Count; i++)
        //    {
        //        list.Add(Skill.TempSkill("S_HoanMeirin_6_0", BattleSystem.instance.AllyList[i], BattleSystem.instance.AllyTeam));
        //    }
        //    BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, new SkillButton.SkillClickDel(this.Del1),
        //      ScriptLocalization.System_SkillSelect.EffectSelect, false, false, true, false, true));
        //}
        //private void Del1(SkillButton Mybutton)
        //{
        //    Target = Mybutton.Myskill.Master;
        //    BattleSystem.instance.AllyTeam.CharacterDraw(Mybutton.Myskill.Master);
        //}
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (base.HoanMeirin_Charged)
            {
                if (this.BChar.BuffFind("B_HoanMeirin_P"))
                {
                    foreach (StackBuff stackbuff in this.BChar.BuffReturn("B_HoanMeirin_P").StackInfo)
                    {
                        stackbuff.RemainTime++;
                    }
                }
                //if (!this.BChar.BuffFind("B_HoanMeirin_P"))
                //{
                //    this.BChar.BuffAdd("B_HoanMeirin_P", this.BChar);
                //}
                this.BChar.BuffAdd("B_HoanMeirin_6_T", this.BChar);
            }
            if (!this.BChar.BuffFind("B_HoanMeirin_P"))
            {
                this.BChar.BuffAdd("B_HoanMeirin_P", this.BChar);
            }
            //if (HoanMeirin_Charged)
            //{
            //    List<Skill> skills = new List<Skill>();
            //    foreach (Skill skill in Target.MyTeam.Skills_UsedDeck)
            //    {
            //        if (skill.Master == Target)
            //        {
            //            skills.Add(skill);
            //        }
            //    }
            //    if (skills.Count > 0)
            //    {
            //        BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skills, new SkillButton.SkillClickDel(this.ReDraw_Del),
            //          ModManager.getModInfo("HoanMeirin").localizationInfo.SystemLocalizationUpdate("BattleDia/SunkedSkillDes"), true));
            //    }
            //}
        }
        //public void ReDraw_Del(SkillButton Mybutton)
        //{
        //    //Skill skill = Mybutton.Myskill;
        //    //skill.ExtendedAdd(new Extended_Lucy_0_1());
        //    //skill.ExtendedAdd(new Extended_Lucy_0_2());
        //    BattleSystem.DelayInput(CustomMethods.I_SkillBackToDeck(Mybutton.Myskill));
        //    BattleSystem.DelayInput(this.Draw(Mybutton.Myskill.Master));
        //    //Debug.Log("选了！");
        //}
        //private IEnumerator Draw(BattleChar battleChar)
        //{
        //    BattleSystem.instance.AllyTeam.CharacterDraw(battleChar);
        //    yield return null;
        //}
       public override void HoanMeirinCharged()
       {
           base.HoanMeirinCharged();
           //this.NotCount = true;
           this.CanUseStun = true;
       }
    }
}