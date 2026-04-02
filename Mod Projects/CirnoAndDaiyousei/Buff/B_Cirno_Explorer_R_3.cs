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
namespace CirnoAndDaiyousei
{
    /// <summary>
    /// 不懈探索
    /// 每次换牌时，先进行一次探底。
    /// 每回合结束时，如果本回合内探底的次数不少于4次，消耗所有“勇气”增益并根据消耗的层数使手中的技能从上到下依次费用消耗减少1点。如果以此方式让至少9个不同的技能减少了费用，进行世纪的大发现（解除该增益，将一张探符「壮绝旅途」加入手牌。查看各调查员未拥有的稀有技能，各个调查员选择1张加入手牌，并使其费用变为0）。
    /// </summary>
    public class B_Cirno_Explorer_R_3 : Buff, IP_TurnEnd
    {
        public override void Init()
        {
            base.Init();
            if (BattleSystem.instance != null && BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Daiyousei_EX());
            }
            if (BattleSystem.instance != null)
            {
                Daiyousei_EX = BattleSystem.instance.GetBattleValue<BV_Daiyousei_EX>();
            }
            else
            {
                Daiyousei_EX = null;
            }
        }
        public void TurnEnd()
        {
            if (Daiyousei_EX.DredgeNum >= 3 && this.BChar.BuffFind("B_Cirno_Explorer_0"))
            {
                int num = this.BChar.BuffReturn("B_Cirno_Explorer_0").StackNum;
                this.BChar.BuffReturn("B_Cirno_Explorer_0").SelfDestroy();
                foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
                {
                    if (num > 0 && skill.ExtendedFind<SkillExtended_Cirno_Explorer_R_3>() == null)
                    {
                        skill.ExtendedAdd(Skill_Extended.DataToExtended(ModItemKeys.SkillExtended_SkillExtended_Cirno_Explorer_R_3));
                        Daiyousei_EX.SkillAdd(skill);
                        num--;
                    }
                }
            }
            if (Daiyousei_EX.Save_Skill.Count >= 9)
            {
                this.SelfDestroy();
                BattleSystem.instance.AllyTeam.LucyChar.BuffRemove("B_Cirno_Explorer_R_3_Record");
                this.BChar.MyTeam.Add(Skill.TempSkill("S_Cirno_Explorer_R_3_0", BChar, BChar.MyTeam), true);
                Daiyousei_EX.Save_Skill.Clear();
                Daiyousei_EX.Save_SkillName.Clear();
                foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                {
                    Del(battleChar);
                }
            }
        }
        private void Del(BattleChar battleChar)
        {
            List<GDESkillData> list = new List<GDESkillData>();
            bool flag = false;
            foreach (GDESkillData i in PlayData.GetMySkills(battleChar.Info.KeyData, true))
            {
                foreach (Skill skill in battleChar.Skills)
                {
                    if (skill.MySkill == i)
                    {
                        flag = true;
                        break;
                    }
                }
                if (!flag && i.Category.Key != GDEItemKeys.SkillCategory_LucySkill && i.Category.Key != GDEItemKeys.SkillCategory_DefultSkill && !i.NoDrop && !i.Lock && i.KeyID != "S_Cirno_Explorer_R_3")
                {
                    list.Add(i);
                }
            }
            List<Skill> list2 = new List<Skill>();
            for (int i = 0; i < list.Count; i++)
            {
                Skill skill = Skill.TempSkill(list[i].KeyID, battleChar, battleChar.MyTeam);
                skill.AP = 0;
                list2.Add(skill);
            }
            if (list2.Count > 0)
            {
                BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list2, Del1, ScriptLocalization.System_SkillSelect.CreateSkill));
            }
        }
        private void Del1(SkillButton Mybutton)
        {
            Mybutton.Myskill.Master.MyTeam.Add(Mybutton.Myskill, NotDraw: true);
        }
        BV_Daiyousei_EX Daiyousei_EX;
    }
}