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
using static BattleTeam;
namespace Koakuma
{
    /// <summary>
    /// 「绿幽灵水晶的命运连锁」
    /// 随机放逐手中的1个技能，随后展示随机3个同类型的通用技能，从中选择1个置入牌库顶。
    /// </summary>
    public class S_Koakuma_Boss_P_9 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            Skill target_skill = BattleSystem.instance.AllyTeam.Skills.FindAll((Skill a) => a.Master != BattleSystem.instance.AllyTeam.LucyChar)?.Random(this.BChar.GetRandomClass().Main);
            if (target_skill == null )
            {
                return;
            }
            target_skill.Except_Koakuma();
            List<Skill> SkillList = new List<Skill>();
            List<GDESkillData> list = new List<GDESkillData>();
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
                    Skill skill = Skill.TempSkill(gdeskillData2.KeyID, target_skill.Master, BattleSystem.instance.AllyTeam).CloneSkill(false, target_skill.Master);
                    SkillList.Add(skill);
                }
            }
            if (target_skill.IsDamage)
            {
                SkillList.RemoveAll(skill => !skill.IsDamage);
            }
            else if (target_skill.IsHeal)
            {
                SkillList.RemoveAll(skill => !skill.IsHeal);
            }
            else
            {
                SkillList.RemoveAll(skill => skill.IsHeal || skill.IsDamage);
            }
            List<Skill> AllSkills = new List<Skill>();
            if (SkillList.Count >= 3)
            {
                int count = SkillList.Count > 3 ? 3 : SkillList.Count;
                var RandomList = SkillList.OrderBy(x => target_skill.Master.GetRandomClass().Main.RandomInt(SkillList.Count)).Take(count);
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
            yield return BattleSystem.I_OtherSkillSelect(SkillList, new SkillButton.SkillClickDel(this.ChoosedSkill_Add), ScriptLocalization.System_SkillSelect.CreateSkill);
        }
        public void ChoosedSkill_Add(SkillButton Mybutton)
        {
            BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill, true);
        }
    }
}