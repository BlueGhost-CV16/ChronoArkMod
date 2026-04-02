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
using NLog.Targets;
using System.Security.Cryptography;
namespace AkiSister
{
	/// <summary>
	/// 枯萎「谷物神的教训」
	/// 向牌库底置入1张「收实者的梨樱草」。
	/// </summary>
    public class S_AkiMinoriko_7 : Skill_Extended_Aki
    {
        //public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        //{
        //    base.SkillUseSingle(SkillD, Targets);
        //    EX_AkiMinoriko_P.FlowerAdd_Deck(this.BChar);
        //}
        //private int num = 1;
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            //this.num = 1;
            BattleSystem.DelayInput(this.Del());
        }
        public IEnumerator Del()
        {
            if (BattleSystem.instance?.AllyTeam == null)
            {
                yield break;
            }
            if (EX_AkiMinoriko_P.PotatoCheck(this.MySkill))
            {
                foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
                {
                    if (skill != this.MySkill)
                    {
                        EX_AkiMinoriko_P.PotatoAdd(skill);
                    }
                }
            }
            yield return new WaitForFixedUpdate();
            List<Skill> SkillList = new List<Skill>();
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
            {
                if (EX_AkiMinoriko_P.PotatoCheck(skill))
                {
                    SkillList.Add(skill);
                }
            }
            if (SkillList.Count > 0)
            {
                List<Skill> ChooseSkillList = new List<Skill>();
                int count = SkillList.Count;
                for (int i = 0; i < count; i++)
                {
                    bool Choosed = false;
                    yield return BattleSystem.I_OtherSkillSelect(SkillList, ChoosedSkill, ScriptLocalization.System_SkillSelect.WasteSkill, back: true);
                    yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
                    if (!Choosed)
                    {
                        break;
                    }
                    void ChoosedSkill(SkillButton skillButton)
                    {
                        Choosed = true;
                        SkillList.Remove(skillButton.Myskill);
                        ChooseSkillList.Add(skillButton.Myskill);
                    }
                }
                if (ChooseSkillList.Count > 0)
                {
                    foreach (Skill skill in ChooseSkillList)
                    {
                        skill.Delete();
                    }
                    EX_AkiMinoriko_P.FlowerAdd(this.BChar, ChooseSkillList.Count);
                }
            }
            EX_AkiMinoriko_P.FlowerAdd(this.BChar);
            BattleSystem.instance.ActWindow.Window.GetSkillData(BattleSystem.instance.AllyTeam);
            yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
            yield return (object)new WaitForSeconds(0.2f);
            //if (EX_AkiSizuha_P.LeafCheck(this.MySkill))
            //{
            //    foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
            //    {
            //        if (skill != this.MySkill)
            //        {
            //            EX_AkiMinoriko_P.PotatoAdd(skill);
            //        }
            //    }
            //}
            //yield return new WaitForFixedUpdate();
            //List<Skill> SkillList = new List<Skill>();
            //foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
            //{
            //    if (EX_AkiSizuha_P.LeafCheck(skill))
            //    {
            //        SkillList.Add(skill);
            //    }
            //}
            //if (SkillList.Count > 0)
            //{
            //    BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(SkillList, this.Del1, ScriptLocalization.System_SkillSelect.WasteSkill, true));
            //}
            //else
            //{
            //    this.Del2();
            //}
            //int num = 1;
            //List<Skill> list = new List<Skill>();
            //list.AddRange(BattleSystem.instance.AllyTeam.Skills);
            //foreach (Skill skill in list)
            //{
            //    if (EX_AkiSizuha_P.LeafCheck(skill) && skill != this.MySkill)
            //    {
            //        num++;
            //        skill.Delete(false);
            //    }
            //}

            //for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
            //{
            //    if (BattleSystem.instance.AllyTeam.Skills[i] != this.MySkill && EX_AkiSizuha_P.LeafCheck(BattleSystem.instance.AllyTeam.Skills[i]))
            //    {
            //        BattleSystem.instance.AllyTeam.Skills[i].Delete();
            //        i--;
            //        num++;
            //    }
            //}
            //yield return new WaitForFixedUpdate();
            //EX_AkiSizuha_P.FlowerAdd(this.BChar, num);
            //for (int i = 0; i < num; i++)
            //{
            //    Skill skill = Skill.TempSkill("S_AkiSizuha_P", this.BChar, this.BChar.MyTeam);
            //    this.BChar.MyTeam.Skills.Add(skill);
            //}
            //yield return null;
        }
        //public void Del1(SkillButton Mybutton)
        //{
        //    if (Mybutton != null)
        //    {
        //        Mybutton.Myskill.Delete();
        //        num++;
        //        List<Skill> SkillList = new List<Skill>();
        //        foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
        //        {
        //            if (EX_AkiSizuha_P.LeafCheck(skill) && skill != Mybutton.Myskill)
        //            {
        //                SkillList.Add(skill);
        //            }
        //        }
        //        if (SkillList.Count > 0)
        //        {
        //            BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, true));
        //            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(SkillList, this.Del1, ScriptLocalization.System_SkillSelect.WasteSkill, true));
        //            return;
        //        }
        //    }
        //    else
        //    {
        //        this.Del2();
        //    }
        //}
        //public void Del2()
        //{
        //    BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, true));
        //    EX_AkiMinoriko_P.FlowerAdd(this.BChar, num);
        //}
        //public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
        //{
        //    base.SkillUseSingleAfter(SkillD, Targets);
        //    BattleSystem.DelayInputAfter(this.Del());
        //}
        //public IEnumerator Del()
        //{
        //    if (EX_AkiMinoriko_P.PotatoCheck(this.MySkill))
        //    {
        //        foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
        //        {
        //            if (skill != this.MySkill)
        //            {
        //                EX_AkiMinoriko_P.PotatoAdd(skill);
        //            }
        //        }
        //    }
        //    yield return new WaitForFixedUpdate();
        //    int num = 1;
        //    List<Skill> list = new List<Skill>();
        //    list.AddRange(BattleSystem.instance.AllyTeam.Skills);
        //    foreach (Skill skill in list)
        //    {
        //        if (EX_AkiMinoriko_P.PotatoCheck(skill) && skill != this.MySkill)
        //        {
        //            num++;
        //            skill.Delete(false);
        //        }
        //    }
        //    //for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
        //    //{
        //    //    if (BattleSystem.instance.AllyTeam.Skills[i] != this.MySkill && EX_AkiMinoriko_P.LeafCheck(BattleSystem.instance.AllyTeam.Skills[i]))
        //    //    {
        //    //        BattleSystem.instance.AllyTeam.Skills[i].Delete();
        //    //        i--;
        //    //        num++;
        //    //    }
        //    //}
        //    yield return new WaitForFixedUpdate();
        //    EX_AkiMinoriko_P.FlowerAdd(this.BChar, num);
        //    //for (int i = 0; i < num; i++)
        //    //{
        //    //    Skill skill = Skill.TempSkill("S_AkiMinoriko_P", this.BChar, this.BChar.MyTeam);
        //    //    this.BChar.MyTeam.Skills.Add(skill);
        //    //}
        //    yield return null;
        //}
    }
}