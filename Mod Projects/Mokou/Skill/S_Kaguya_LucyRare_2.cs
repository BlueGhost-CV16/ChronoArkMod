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
	/// 「永夜归返」-储存的Buff列表
	/// &a
	/// &b
	/// &c
	/// &d
	/// </summary>
    public class S_Kaguya_LucyRare_2:Skill_Extended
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
                //string AP = Record.Record_AP.ToString();
                List<List<string>> All_list = new List<List<string>>();
                for (int i = 0; i < Record.Record_Ally.Count; i++)
                {
                    List<string> Char_list = new List<string>();
                    //Debug.Log("找到对应的角色");
                    foreach (BattleChar battleChar in BattleSystem.instance?.AllyTeam.Chars)
                    {
                        if (battleChar.Info.KeyData == Record.Record_Ally[i][0])
                        {
                            if (battleChar.IsDead)
                            {
                                Char_list?.Add(battleChar.Info.Name);
                                Char_list?.Add(ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/Dead"));
                                continue;
                            }
                            Debug.Log(Record.Record_Ally[i][0]);
                            Char_list?.Add(battleChar.Info.Name);
                            int num = 0;
                            foreach (Buff item in Record.Record_Buff[i])
                            {
                                Char_list?.Add(item.BuffData.Name);
                                //Debug.Log("调整BUFF");
                                if (Record.Record_Buff_HP[i][num] > 0)
                                {
                                    Char_list?.Add(Record.Record_Buff_HP[i][num].ToString());
                                }
                                num++;
                            }
                        }
                    }
                    //Debug.Log("调整体力极限");
                    //Debug.Log("调整血量");    
                    All_list?.Add(Char_list);
                }
                //for (int i = 0; i < All_list.Count; i++)
                //{
                //    Debug.Log(All_list[i][0]);
                //}
                string All_text = "";
                for (int i = 0; i < All_list.Count; i++)
                {
                    string text = null;
                    for (int j = 0; j < All_list[i].Count; j++)
                    {
                        text += All_list[i][j];
                        text += " ";
                    }
                    All_text += text + "\r\n";
                }
                return base.DescExtended(desc)?.
                  Replace("&a", All_text);
                  //Replace("&b", All_text[1]).
                  //Replace("&c", All_text[2]).
                  //Replace("&d", All_text[3]);
            }
            else
            {
                return base.DescExtended(desc)?.
                  Replace("&a", ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Skill/S_Kaguya_LucyRare_1/NotSave"));
                  //Replace("&b", " ").Replace("&c", " ").Replace("&d", " ");
            }
        }
        public BV_Kaguya_LucyRare_Record Record;
    }
}