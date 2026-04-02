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
namespace Koakuma
{
    /// <summary>
    /// 小恶魔
    /// Passive:
    /// 每回合抽牌前，进行1次魔法书收集；每回合抽牌后，进行1次阅读。
    /// 升到4级时，从小恶魔和司书中，选择一条契约。
    /// </summary>
    public class P_Koakuma : Passive_Char, IP_BattleStart_Ones, IP_DrawNumChange, IP_PlayerTurn, IP_LevelUp, IP_OneSkillLeaveExclude
    {
        public bool NoSkill = true;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public void BattleStart(BattleSystem Ins)
        {
            this.BChar.BuffAdd("B_Koakuma_P", this.BChar);
            CustomMethods.MagicBook_Name_Used.Clear();
        }
        public void DrawNumChange(int DrawNum, out int OutNum)
        {
            BattleSystem.DelayInput(CustomMethods.MagicBook_Collect(this.BChar));
            OutNum = DrawNum;
        }
        public void Turn()
        {
            CustomMethods.Reading = false;
            CustomMethods.Read_Again();
        }
        public void LevelUp()
        {
            if (this.MyChar.LV >= 4 && NoSkill)
            {
                NoSkill = false;
                List<Skill> list = new List<Skill>
                {
                    Skill.TempSkill("S_Koakuma_R_P_0", this.MyChar.GetBattleChar, PlayData.TempBattleTeam),
                    Skill.TempSkill("S_Koakuma_R_P_1", this.MyChar.GetBattleChar, PlayData.TempBattleTeam)
                };
                if (PlayData.TSavedata.Party.Find((Character a) => a.KeyData == "Patchouli" || a.KeyData == "PatchouliKnowledge") != null)
                {
                    list.Add(Skill.TempSkill("S_Koakuma_R_P_2", this.MyChar.GetBattleChar, PlayData.TempBattleTeam));
                }
                string desc = CustomMethods.KoakumaLanguage("Battle/Description/P_Koakuma");
                FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, new SkillButton.SkillClickDel(this.SkillGet), desc, false, true, false, true, true));
            }
        }
        void SkillGet(SkillButton Mybutton)
        {
            Mybutton.Myskill.Master.Info.UseSoulStone(Mybutton.Myskill);
            UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
        }
        public void OnOneSkillLeaveExclude(Skill skill)
        {
            this.BChar.MagicPower_Change(1);
        }
    }
}