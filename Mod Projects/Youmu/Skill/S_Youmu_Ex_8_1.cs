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
using System.Security.Cryptography;
namespace Youmu
{
    public class S_Youmu_Ex_8_1: S_Youmu_8
    {
        public List<Skill> skillList = new List<Skill>();
        public override bool Terms()
        {
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_8_1" && BattleSystem.instance != null)
            {
                return EX_ability_Youmu.CheckCard(3, this.BChar);
            }
            return true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            EX_ability_Youmu.SpellCardChange(-3, this.BChar);
            List<Skill> list = new List<Skill>();
            List<GDESkillData> list2 = new List<GDESkillData>();
            foreach (GDESkillData item in PlayData.ALLSKILLLIST)
            {
                if (item.User == "Youmu" && !item.Disposable)
                {
                    list2.Add(item);
                }
            }
            for (int i = 0; i < 5; i++)
            {
                GDESkillData gDESkillData = list2.Random(BChar.GetRandomClass().Main);
                list2.Remove(gDESkillData);
                list.Add(Skill.TempSkill(gDESkillData.Key, BChar, BChar.MyTeam));
                list[i].isExcept = true;
                Skill_Extended skill_Extended = new Skill_Extended
                {
                    APChange = -1 
                };
                //list[i].APChange = -1;
                list[i].AutoDelete = 2;
                list[i].ExtendedAdd(skill_Extended);
            }
            skillList.AddRange(list);
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skillList, Del, "", back: false));
        }
        public void Del(SkillButton Mybutton)
        {
            skillList.Remove(Mybutton.Myskill);
            BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill, NotDraw: true);
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skillList, Del2, "", back: false));
            //Debug.Log("选了！");
        }
        public void Del2(SkillButton Mybutton)
        {
            skillList.Remove(Mybutton.Myskill);
            BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill, NotDraw: true);
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skillList, Del3, "", back: false));
            //Debug.Log("选了！");
        }
        public void Del3(SkillButton Mybutton)
        {
            skillList.Remove(Mybutton.Myskill);
            BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill, NotDraw: true);
            //BattleSystem.DelayInput(UseSuperCard(this.BChar, 3));
            //Debug.Log("选完了！");
        }
    }
}