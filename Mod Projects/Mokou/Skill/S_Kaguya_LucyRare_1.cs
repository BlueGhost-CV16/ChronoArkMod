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
	/// 「永夜归返」-储存的角色列表
	/// 储存下来的角色状态：
	/// &a
	/// &b
	/// &c
	/// &d
	/// </summary>
    public class S_Kaguya_LucyRare_1:Skill_Extended
    {
        public bool RecordCheck()
        {
            if (this.Record == null && BattleSystem.instance != null)
            {
                this.Record = (BattleSystem.instance.GetBattleValue<BV_Kaguya_LucyRare_Record>() as BV_Kaguya_LucyRare_Record);
            }
            return this.Record != null;
        }
        public override void Init()
        {
            base.Init();
            this?.RecordCheck();
        }
        public override string DescExtended(string desc)
        {
            if (BattleSystem.instance != null && this.RecordCheck())
            {
                string AP = Record.Record_AP.ToString();
                List<List<string>> All_list = new List<List<string>>();
                for (int i = 0; i < Record.Record_Ally.Count; i++)
                {
                    List<string> Char_list = new List<string>();
                    //Debug.Log("找到对应的角色");
                    foreach (BattleChar battleChar in BattleSystem.instance?.AllyTeam.Chars)
                    {
                        if (battleChar.Info.KeyData == Record.Record_Ally[i][0])
                        {
                            Debug.Log(Record.Record_Ally[i][0]);
                            Char_list?.Add(battleChar.Info.Name);
                            if (Record.Record_Ally[i][3] == "Dead")
                            {
                                Char_list?.Add(ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/Dead"));
                                //Debug.Log("死人");
                            }
                            else if (Record.Record_Ally[i][3] == "Alive")
                            {
                                Char_list?.Add(ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/Alive"));
                                //Debug.Log("活人");
                            }
                            Char_list?.Add(Record.Record_Ally[i][1]);
                            Char_list?.Add(Record.Record_Ally[i][2]);
                        }
                    }
                    //Debug.Log("调整体力极限");
                    //Debug.Log("调整血量");    
                    All_list?.Add(Char_list);
                }
                string text = "";
                for (int i = 0; i < All_list.Count; i++)
                {
                    text += All_list[i][0] + " " + All_list[i][1] + "\r\n" +
                      ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/Rec") + All_list[i][2] + " " +
                      ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/HP") + All_list[i][3] + "\r\n";
                }
                return base.DescExtended(desc)?.Replace("&a", AP).Replace("&b", text);
                  //Replace("&c", All_list[1][0] + " " + All_list[1][1] +
                  //ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/Rec") + All_list[1][2] + " " +
                  //ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/HP") + All_list[1][3]).
                  //Replace("&d", All_list[2][0] + " " + All_list[2][1] +
                  //ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/Rec") + All_list[2][2] + " " +
                  //ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/HP") + All_list[2][3]).
                  //Replace("&e", All_list[3][0] + " " + All_list[3][1] +
                  //ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/Rec") + All_list[3][2] + " " +
                  //ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/HP") + All_list[3][3]);
            }
            else
            {
                return base.DescExtended(desc)?.Replace("&a", ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/NotSave")).
                  Replace("&b", "");
                //Replace("&c", "").Replace("&d", "").Replace("&e", "");
            }
        }
        public BV_Kaguya_LucyRare_Record Record;
    }
}