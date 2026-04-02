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
	/// 「绿幽灵水晶之书」
	/// 只能指向魔法书，揭露指向魔法书的真名。
	/// </summary>
    public class S_Koakuma_P_9_1 : Skill_Extended_SelectBook
    {
        public override bool SkillTargetSelectExcept(Skill ExceptSkill)
        {
            return ExceptSkill.Master.IsLucyNoC || base.SkillTargetSelectExcept(ExceptSkill);
        }
        public override void SkillTargetSingle(List<Skill> Targets)
        {
            base.SkillTargetSingle(Targets);
            Targets[0]?.Except_Koakuma();
            List<Skill> SkillList = new List<Skill>();
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.Chars)
            {
                if (battleChar != Targets[0].Master)
                {
                    List<Skill> skills = battleChar.GetSkill_Koakuma(Targets[0].Master);
                    if (Targets[0].IsDamage)
                    {
                        skills.RemoveAll(skill => !skill.IsDamage);
                    }
                    else if (Targets[0].IsHeal)
                    {
                        skills.RemoveAll(skill => !skill.IsHeal);
                    }
                    else
                    {
                        skills.RemoveAll(skill => skill.IsHeal || skill.IsDamage);
                    }
                    SkillList.AddRange(skills);
                }
            }
            if (SkillList.Count < 5)
            {
                List<GDESkillData> list = new List<GDESkillData>();
                List<Skill> list2 = new List<Skill>();
                foreach (GDESkillData gdeskillData in PlayData.ALLSKILLLIST)
                {
                    if (gdeskillData.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
                    {
                        list.Add(gdeskillData);
                    }
                }
                foreach (GDESkillData gdeskillData2 in list)
                {
                    if (gdeskillData2 != null && !gdeskillData2.KeyID.IsNullOrEmpty())
                    {
                        Skill skill = Skill.TempSkill(gdeskillData2.KeyID, Targets[0].Master, BattleSystem.instance.AllyTeam).CloneSkill(false, Targets[0].Master);
                        list2.Add(skill);
                    }
                }
                if (Targets[0].IsDamage)
                {
                    list2.RemoveAll(skill => !skill.IsDamage);
                }
                else if (Targets[0].IsHeal)
                {
                    list2.RemoveAll(skill => !skill.IsHeal);
                }
                else
                {
                    list2.RemoveAll(skill => skill.IsHeal || skill.IsDamage);
                }
                SkillList.AddRange(list2);
            }
            List<Skill> AllSkills = new List<Skill>();
            if (SkillList.Count >= 5)
            {
                int count = SkillList.Count > 5 ? 5 : SkillList.Count;
                var RandomList = SkillList.OrderBy(x => Targets[0].Master.GetRandomClass().Main.RandomInt(SkillList.Count)).Take(count);
                AllSkills.AddRange(RandomList);
            }
            else
            {
                AllSkills.AddRange(SkillList);
            }
            if (AllSkills.Count > 0)
            {
                BattleSystem.DelayInput(this.Del(AllSkills));
            }
        }
        IEnumerator Del(List<Skill> SkillList)
        {
            for (int i = 0; i < 3; i++)
            {
                yield return BattleSystem.I_OtherSkillSelect(SkillList, ChoosedSkill, ScriptLocalization.System_SkillSelect.CreateSkill, back: false);
                yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
                void ChoosedSkill(SkillButton skillButton)
                {
                    SkillList.Remove(skillButton.Myskill);
                    BattleSystem.instance.AllyTeam.Add(skillButton.Myskill, true);
                    Skill_Extended skill_Extended = PlayData.GetBattleEnforce(skillButton.Myskill).Random(this.BChar.GetRandomClass().Main);
                    if (skill_Extended != null)
                    {
                        skillButton.Myskill.ExtendedAdd_Battle(skill_Extended);
                        skillButton.Myskill.MyButton.InputData(skillButton.Myskill);
                    }
                }
            }
        }
    }
}