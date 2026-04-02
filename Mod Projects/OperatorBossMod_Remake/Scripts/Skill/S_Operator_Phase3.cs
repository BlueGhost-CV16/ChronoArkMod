using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;
using UnityEngine.AI;
using System.Linq;

namespace OperatorBossMod_Remake
{
    public class S_Operator_Phase3 : Skill_Extended 
    {
        Dictionary<Skill, BattleChar> Skill_Target;
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleEnemy Inside = BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == "Operator_Phase3Ex_Inside");
            BattleEnemy Outside = BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == "Operator_Phase3Ex_Outside");
            BattleEnemy TimeCore = BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == "Operator_TimeCore");
            if (Inside != null || Outside != null || TimeCore != null)
            {
                return;
            }
            Skill_Target = new Dictionary<Skill, BattleChar>();
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                Skill skill = Skill.TempSkill("S_Operator_Phase3_Choice", battleChar, battleChar.MyTeam);
                skill.MySkill.Name = battleChar.Info.Name;
                Skill_Target.Add(skill, battleChar);
            }
            if (Skill_Target.Count >= 1)
            {
                BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect
                  (Skill_Target.Keys.ToList(), new SkillButton.SkillClickDel(this.Del),
                  "生成2个该角色的技能，该角色进入封闭空间", ManaView: false, ShowFace: false));
            }
        }
        public void Del(SkillButton Mybutton)
        {
            BattleChar battleChar = Skill_Target[Mybutton.Myskill];
            battleChar.BuffAdd("B_Operator_Phase3", this.BChar, PlusTagPer: 999);
            List<GDESkillData> list = new List<GDESkillData>();
            foreach (Skill skill in battleChar.Skills)
            {
                if (skill.Master == battleChar && skill.MySkill.User == battleChar.Info.KeyData && !skill.MySkill.Rare)
                {
                    list.Add(new GDESkillData(skill.MySkill.KeyID));
                }
            }
            if (list.Count == 0)
            {
                foreach (GDESkillData gdeskillData in PlayData.ALLSKILLLIST)
                {
                    if (gdeskillData.User == battleChar.Info.KeyData)
                    {
                        list.Add(gdeskillData);
                    }
                }
            }
            for (int i = 0; i < 2; i++)
            {
                Skill skill = Skill.TempSkill(list.Random(battleChar.GetRandomClass().Main).Key, battleChar, BattleSystem.instance.AllyTeam).CloneSkill();
                skill.isExcept = true;
                BattleSystem.instance.AllyTeam.Add(skill, true);
            }
            Debug.Log("准备生成惩罚系统");
            BattleSystem.DelayInput(BattleSystem.instance.NewEnemy("Operator_Queue_Phase3Ex_LastBoss"));
        }
    }
    public class S_Operator_Phase3Ex_Inside : Skill_Extended, IP_TargetAI
    {
        public List<BattleChar> TargetAI(BattleEnemy MyBchar)
        {
            List<BattleChar> list = new List<BattleChar>();
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (battleChar.BuffFind("B_Operator_Phase3"))
                {
                    list.Add(battleChar);
                    break;
                }

            }
            return list;
        }
    }
    public class S_Operator_Phase3Ex_Outside : Skill_Extended
    {
        public List<BattleChar> TargetAI(BattleEnemy MyBchar)
        {
            List<BattleChar> list = new List<BattleChar>();
            list.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (battleChar.BuffFind("B_Operator_Phase3"))
                {

                    list.Remove(battleChar);
                    break;
                }

            }
            return list;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            List<BattleChar> list = new List<BattleChar>();
            list.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (battleChar.BuffFind("B_Operator_Phase3"))
                {
                    list.Remove(battleChar);
                    break;
                }
            }
            Targets.Clear();
            Targets.AddRange(list);
        }
    }
    public class B_Operator_Phase3Ex_T : Buff 
    {
        public override void BuffStat()
        {
            base.BuffStat();
            this.PlusPerStat.Damage = -25 * base.StackNum;
            this.PlusStat.def = (float)(-25 * base.StackNum);
        }

    }
}

