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
using Spine;
namespace Youmu
{
	/// <summary>
	/// 狱炎剑「业风闪影阵」
	/// 展示三张妖梦的专属技能，选择一张加入手卡，并使其附带费用消耗-1，放逐，两回合后弃牌。
	/// </summary>
    public class S_Youmu_Ex_8_0 : S_Youmu_8
    {
        public List<Skill> skillList = new List<Skill>();
        public override bool Terms()
        {
            if (this.MySkill.MySkill.KeyID == "S_Youmu_Ex_8_0" && BattleSystem.instance != null)
            {
                return EX_ability_Youmu.CheckCard(1, this.BChar);
            }
            return true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            EX_ability_Youmu.SpellCardChange(-1, this.BChar);
            List<Skill> list = new List<Skill>();
            List<GDESkillData> list2 = new List<GDESkillData>();
            foreach (GDESkillData item in PlayData.ALLSKILLLIST)
            {
                if (item.User == "Youmu" && !item.Disposable)
                {
                    list2.Add(item);
                }
            }
            for (int i = 0; i < 3; i++)
            {
                GDESkillData gDESkillData = list2.Random(BChar.GetRandomClass().Main);
                list2.Remove(gDESkillData);
                list.Add(Skill.TempSkill(gDESkillData.Key, BChar, BChar.MyTeam));
                list[i].isExcept = true;
                Skill_Extended skill_Extended = new Skill_Extended();
                list[i].APChange = -1;
                list[i].AutoDelete = 2;
                list[i].ExtendedAdd(skill_Extended);
            }
            skillList.AddRange(list);
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skillList, Del, "", back: false));
        }
        public void Del(SkillButton Mybutton)
        {
            BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill, NotDraw: true);
            //BattleSystem.DelayInput(UseSuperCard(this.BChar, 1));
            //Debug.Log("选了！");
        }
    }
}