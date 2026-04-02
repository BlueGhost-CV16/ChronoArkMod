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
using static System.Net.Mime.MediaTypeNames;
namespace Koakuma
{
    /// <summary>
    /// 红魔「午夜小憩」
    /// 放逐指向的技能，抽取2个技能，使小恶魔获得2点魔力。
    /// 如果放逐了战斗开始时不在牌库中的技能，额外恢复2点法力值。
    /// </summary>
    public class S_Koakuma_Knight_Lucy_0 : Skill_Extended
    {
        readonly Dictionary<string, bool> AllSkills = new Dictionary<string, bool>()
        {
            { "FakeMagic" , false },
            { "MagicCard", false },
            { "MagicDevice", false },
            { "Music", false },
            { "Sword", false }
        };
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            if (BattleSystem.instance != null )
            {
                foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.Chars)
                {
                    if (battleChar.Info.KeyData == "Koakuma_Knight")
                    {
                        foreach (Skill skill in battleChar.Skills)
                        {
                            switch (skill.MySkill.KeyID)
                            {
                                case "S_Koakuma_Knight_P_FakeMagic_0":
                                    AllSkills["FakeMagic"] = true;
                                    break;
                                case "S_Koakuma_Knight_P_MagicCard_0":
                                    AllSkills["MagicCard"] = true;
                                    break;
                                case "S_Koakuma_Knight_P_MagicDevice_0":
                                    AllSkills["MagicDevice"] = true;
                                    break;
                                case "S_Koakuma_Knight_P_Music_0":
                                    AllSkills["Music"] = true;
                                    break;
                                case "S_Koakuma_Knight_P_Sword_0":
                                    AllSkills["Sword"] = true;
                                    break;
                            }
                        }
                    }
                }
            }
        }
        public override string DescExtended(string desc)
        {
            string text = "";
            foreach (var skill in AllSkills)
            {
                if (skill.Value)
                {
                    text += "\n" + CustomMethods.KoakumaLanguage("Battle/Description/S_Koakuma_Knight_Lucy_0_" + skill.Key);
                }
            }
            return base.DescExtended(desc).Replace("&a", text);
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.instance.AllyTeam.Draw(2);
            foreach (var skill in AllSkills)
            {
                if (skill.Value)
                {
                    switch (skill.Key)
                    {
                        case "FakeMagic":
                            List<Skill> SkillList = new List<Skill>();
                            SkillList.AddRange(BattleSystem.instance.AllyTeam.Skills);
                            SkillList.Remove(this.MySkill);
                            if (SkillList.Count > 0)
                            {
                                BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(SkillList,
                                  new SkillButton.SkillClickDel(this.ChoosedSkill_Except), ScriptLocalization.System_SkillSelect.King_1, back: true));
                            }
                            break;
                        case "MagicCard":
                            Targets[0].NewGhostBook();
                            break;
                        case "MagicDevice":
                            BattleSystem.DelayInput(this.Del());
                            break;
                        case "Music":
                            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
                            {
                                this.BChar.MyTeam.BasicSkillRefill(battleChar, battleChar.BattleBasicskillRefill);
                                this.BChar.MyTeam.BasicSkillRefill(battleChar, battleChar.BattleBasicskillRefill);
                            }
                            break;
                        case "Sword":
                            Skill skill1 = Skill.TempSkill("S_Koakuma_Knight_P_Sword_1", Targets[0], Targets[0].MyTeam);
                            skill1.Counting = 2;
                            BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(Targets[0], skill1, UseButton: false));
                            break;
                    }
                }
            }
        }
        public void ChoosedSkill_Except(SkillButton Mybutton)
        {
            Mybutton.Myskill.Except_Koakuma();
            BattleSystem.instance.AllyTeam.Draw(2);
        }
        IEnumerator Del()
        {
            List<Skill> SkillList = new List<Skill>();
            SkillList.AddRange(BasicMethods.BV_ExceptDeck.TryGetExcptedSkills());
            if (SkillList.Count > 0)
            {
                yield return BattleSystem.I_OtherSkillSelect(SkillList, ChoosedSkill, ScriptLocalization.System_SkillSelect.CreateSkill, back: true);
                yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
                void ChoosedSkill(SkillButton skillButton)
                {
                    BasicMethods.BV_ExceptDeck.RemoveSkill(skillButton.Myskill);
                    BattleSystem.instance.AllyTeam.Add(skillButton.Myskill, true);
                }
            }
        }
    }
}