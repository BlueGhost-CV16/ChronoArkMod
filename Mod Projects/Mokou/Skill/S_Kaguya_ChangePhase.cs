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
namespace Mokou
{
	/// <summary>
	/// 难题继续
	/// 立即检查一次当前难题完成情况。
	/// 结算当前难题，并进入下一阶段。
	/// </summary>
    public class S_Kaguya_ChangePhase:Skill_Extended
    {
        public bool MainCheck()
        {
            if (this.Main_P == null)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
                {
                    if (battleChar.Info.KeyData == "Kaguya")
                    {
                        this.Main_P = (battleChar.BuffReturn("B_Kaguya_P", false) as B_Kaguya_P);
                        break;
                    }
                }
            }
            return this.Main_P != null;
        }
        public override void Init()
        {
            base.Init();
            this.MainCheck();
            this.OnePassive = true;
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
            {
                bool Conundrum = false;
                switch (skill)
                {
                    case Skill _ when skill.MySkill.KeyID == "S_Kaguya_1_S":
                        EX_ability_Mokou.Turn_ChackConundrum(0, BattleSystem.instance.GetBattleValue<BV_Kaguya_EX>().ChackConundrum);
                        skill.Except();
                        Conundrum = true;
                        break;
                    case Skill _ when skill.MySkill.KeyID == "S_Kaguya_2_S":
                        EX_ability_Mokou.Turn_ChackConundrum(1, BattleSystem.instance.GetBattleValue<BV_Kaguya_EX>().ChackConundrum);
                        skill.Except();
                        Conundrum = true;
                        break;
                    case Skill _ when skill.MySkill.KeyID == "S_Kaguya_3_S":
                        EX_ability_Mokou.Turn_ChackConundrum(2, BattleSystem.instance.GetBattleValue<BV_Kaguya_EX>().ChackConundrum);
                        skill.Except();
                        Conundrum = true;
                        break;
                    case Skill _ when skill.MySkill.KeyID == "S_Kaguya_4_S":
                        EX_ability_Mokou.Turn_ChackConundrum(3, BattleSystem.instance.GetBattleValue<BV_Kaguya_EX>().ChackConundrum);
                        skill.Except();
                        Conundrum = true;
                        break;
                }
                if (Conundrum)
                {
                    break;
                }
            }
            if (MainCheck())
            {
                if (EX_ability_Mokou.ChackConundrum(Main_P.BChar))
                {
                    Main_P.Achieve += 1;
                    BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd("B_Kaguya_Lucy_" + Main_P.Phase, Main_P.BChar, false, 0, false, -1, false);
                    Main_P.Achievement[Main_P.Phase - 1] = 1;
                    //foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
                    //{
                    //    battleChar.BuffAdd("B_Kaguya_S_Achieve", this.BChar, false, 0, false, -1, false);
                    //}
                }
                else
                {
                    Main_P.BChar.BuffAdd("B_Kaguya_S_Fail", Main_P.BChar, false, 0, false, -1, false);
                }
                EX_ability_Mokou.CleanConundrum(Main_P.BChar);
                if (Main_P.Phase == 4)
                {
                    Main_P.BChar.BuffAdd("B_Kaguya_S_5", Main_P.BChar, false, 0, false, -1, false);
                }
                Main_P.BChar.ParticleOut(Skill.TempSkill("SP_Kaguya_ChangePhase", Main_P.BChar, Main_P.BChar.MyTeam), Main_P.BChar);
                Main_P.BChar.BuffAdd("B_Kaguya_P_1", Main_P.BChar, false, 0, false, -1, false);
            }
            BattleSystem.DelayInputAfter(Main_P.ConundrumAdd());
        }
        public B_Kaguya_P Main_P;
    }
}