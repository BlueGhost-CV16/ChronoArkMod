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
using BasicMethods;
using System.Windows.Forms;
namespace Koakuma
{
    /// <summary>
    /// 小恶魔剑士
    /// Passive:
    /// 使用魔力施展剑技的能力-其他友军使用固定技能时，以倒计时2释放“剑技「迅捷剑技」”。
    /// 每有1个技能进入放逐牌库，获得1点<color=#ED8B9A>魔力</color>。
    /// </summary>
    public class P_Koakuma_Knight : Passive_Char, IP_SkillUse_BasicSkill, IP_OnSkillExcept, IP_LevelUp, IP_BattleStart_Ones//, IP_BattleStart_UIOnBefore
    {
        public int NoSkill = 1;
        public bool RareSkill = true;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void SkillUseBasicSkill(Skill skill)
        {
            if (skill.Master != this.BChar)
            {
                this.BChar.BuffAdd("B_Koakuma_Knight_P", this.BChar);
                Skill skill1 = Skill.TempSkill("S_Koakuma_Knight_P_Sword_1", this.BChar, this.BChar.MyTeam);
                skill1.Counting = 2;
                BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(this.BChar, skill1, Quick: true, UseButton: false));
            }
        }
        public bool OnSkillExcept(Dictionary<Skill, SkillLocation> exceptSkills)
        {
            foreach (var skill in exceptSkills)
            {
                if (!skill.Key.IsEthereal())
                {
                    this.BChar.MagicPower_Change();
                }
            }
            return true;
        }
        //public void BattleStartUIOnBefore(BattleSystem Ins)
        //{
        //    AllySummon.NewGhostBook(this.BChar);
        //    if (this.BChar.Info.LV >= 4)
        //    {
        //        Skill input = Skill.TempSkill("S_Koakuma_Knight_1", this.BChar, this.BChar.MyTeam);
        //        BattleSystem.instance.AllyTeam.Skills_Deck.InsertRandom(this.BChar.GetRandomClass().Main, input);
        //        AllySummon.NewGhostBook(this.BChar);
        //    }
        //}
        public void BattleStart(BattleSystem Ins)
        {
            AllySummon.NewGhostBook(this.BChar);
            if (this.BChar.Info.LV >= 4)
            {
                Skill input = Skill.TempSkill("S_Koakuma_Knight_1", this.BChar, this.BChar.MyTeam);
                BattleSystem.instance.AllyTeam.Skills_Deck.InsertRandom(this.BChar.GetRandomClass().Main, input);
                AllySummon.NewGhostBook(this.BChar);
            }
        }
        public void LevelUp()
        {
            //if (RareSkill)
            //{
            //    RareSkill = false;
            //    this.MyChar.UseSoulStone(Skill.TempSkill("S_Koakuma_Knight_1", this.MyChar.GetBattleChar, PlayData.TempBattleTeam));
            //    UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
            //}
            if (this.MyChar.LV / 2 >= NoSkill)
            {
                NoSkill++;
                List<GDESkillData> list = new List<GDESkillData>();
                list.AddRange(Character.DataToSkill(MyChar.SkillDatas));
                list.Add(MyChar.BasicSkill.SkillInfo);
                List<Skill> list1 = new List<Skill>();
                foreach (string keyid in CheckSkills)
                {
                    if (list.Any((GDESkillData a) => a.KeyID == keyid + "_0"))
                    {
                        continue;
                    }
                    list1.Add(Skill.TempSkill(keyid, this.MyChar.GetBattleChar, PlayData.TempBattleTeam));
                }
                //{
                //    Skill.TempSkill("S_Koakuma_Knight_P_FakeMagic", this.MyChar.GetBattleChar, PlayData.TempBattleTeam),
                //    Skill.TempSkill("S_Koakuma_Knight_P_MagicCard", this.MyChar.GetBattleChar, PlayData.TempBattleTeam),
                //    Skill.TempSkill("S_Koakuma_Knight_P_MagicDevice", this.MyChar.GetBattleChar, PlayData.TempBattleTeam),
                //    Skill.TempSkill("S_Koakuma_Knight_P_Music", this.MyChar.GetBattleChar, PlayData.TempBattleTeam),
                //    Skill.TempSkill("S_Koakuma_Knight_P_Sword", this.MyChar.GetBattleChar, PlayData.TempBattleTeam)
                //};
                if (list1.Count > 0)
                {
                    FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list1, new SkillButton.SkillClickDel(this.SkillGet),
                        CustomMethods.KoakumaLanguage("Battle/Description/P_Koakuma_Knight"), false, true, false, true, true));
                }
            }
        }
        void SkillGet(SkillButton Mybutton)
        {
            Mybutton.Myskill.Master.Info.UseSoulStone(Skill.TempSkill(Mybutton.Myskill.MySkill.KeyID + "_0", this.MyChar.GetBattleChar, PlayData.TempBattleTeam));
            UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
        }
        readonly List<string> CheckSkills = new List<string>
        {
            "S_Koakuma_Knight_P_FakeMagic",
            "S_Koakuma_Knight_P_MagicCard",
            "S_Koakuma_Knight_P_MagicDevice",
            "S_Koakuma_Knight_P_Music",
            "S_Koakuma_Knight_P_Sword"
        };
    }
}