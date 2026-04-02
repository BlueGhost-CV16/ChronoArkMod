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

namespace AkiSister
{
    public class BV_AkiSister_EX
    {
        public BV_AkiSister_EX()
        {
            this.SkillCheck();
        }
        public void SkillCheck()
        {
            Debug.Log("新建BV");
            BattleChar AkiMinoriko = null;
            BattleChar AkiSizuha = null;
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                if (battleChar.Info.KeyData == "AkiMinoriko")
                {
                    AkiMinoriko = battleChar;
                    Debug.Log("找到秋穰子");
                }
                if (battleChar.Info.KeyData == "AkiSizuha")
                {
                    AkiSizuha = battleChar;
                    Debug.Log("找到秋静叶");
                }
            }
            Debug.Log(AkiMinoriko != null && AkiSizuha != null);
            if (AkiMinoriko != null && AkiSizuha != null)
            {
                Debug.Log("找到秋静叶与秋穰子");
                if ((AkiMinoriko.Info.SkillDatas.Any((CharInfoSkillData x) => x.SkillInfo.KeyID == "S_AkiMinoriko_R_1") ||
                  AkiMinoriko.Info.BasicSkill.SkillInfo.KeyID == "S_AkiMinoriko_R_1") && 
                  (AkiSizuha.Info.SkillDatas.Any((CharInfoSkillData x) => x.SkillInfo.KeyID == "S_AkiSizuha_R_1") ||
                  AkiSizuha.Info.BasicSkill.SkillInfo.KeyID == "S_AkiSizuha_R_1"))
                {
                    Debug.Log("置入合体技1");
                    Skill skill = Skill.TempSkill("S_Aki_R_1", AkiMinoriko, AkiMinoriko.MyTeam);
                    BattleSystem.instance.AllyTeam.Skills_Deck.Insert(BattleSystem.instance.AllyTeam.Skills_Deck.Count - 1, skill);
                }
                if ((AkiMinoriko.Info.SkillDatas.Any((CharInfoSkillData x) => x.SkillInfo.KeyID == "S_AkiMinoriko_R_2") ||
                  AkiMinoriko.Info.BasicSkill.SkillInfo.KeyID == "S_AkiMinoriko_R_2") && 
                  (AkiSizuha.Info.SkillDatas.Any((CharInfoSkillData x) => x.SkillInfo.KeyID == "S_AkiSizuha_R_2") ||
                  AkiSizuha.Info.BasicSkill.SkillInfo.KeyID == "S_AkiSizuha_R_2"))
                {
                    Debug.Log("置入合体技2");
                    Skill skill = Skill.TempSkill("S_Aki_R_2", AkiSizuha, AkiSizuha.MyTeam);
                    BattleSystem.instance.AllyTeam.Skills_Deck.Insert(BattleSystem.instance.AllyTeam.Skills_Deck.Count - 1, skill);
                }
                if ((AkiMinoriko.Info.SkillDatas.Any((CharInfoSkillData x) => x.SkillInfo.KeyID == "S_AkiMinoriko_R_3") ||
                  AkiMinoriko.Info.BasicSkill.SkillInfo.KeyID == "S_AkiMinoriko_R_3") &&
                  (AkiSizuha.Info.SkillDatas.Any((CharInfoSkillData x) => x.SkillInfo.KeyID == "S_AkiSizuha_R_3") ||
                  AkiSizuha.Info.BasicSkill.SkillInfo.KeyID == "S_AkiSizuha_R_3"))
                {
                    Debug.Log("置入合体技3");
                    Skill skill = Skill.TempSkill("S_Aki_R_3", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
                    BattleSystem.instance.AllyTeam.Skills_Deck.Insert(BattleSystem.instance.AllyTeam.Skills_Deck.Count - 1, skill);
                }
            }
        }
    }
}
