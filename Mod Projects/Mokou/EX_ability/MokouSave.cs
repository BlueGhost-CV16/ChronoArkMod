using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using GameDataEditor;
using I2.Loc;
using DarkTonic.MasterAudio;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using Debug = UnityEngine.Debug;
using ChronoArkMod.ModData.Settings;
namespace Mokou
{
    public class MokouSave
	{
		public static void Init()
		{
			MokouSave.SavePath = Application.persistentDataPath + "/Mokou/MokouSave.json";
			MokouSave.ReadMokouSave();
		}
		public static void ReadMokouSave()
		{
			//Debug.Log("Reading ExpertPlus Characters...");
			try
			{
				if (File.Exists(MokouSave.SavePath))
				{
					using (StreamReader streamReader = new StreamReader(MokouSave.SavePath))
					{
						string text;
						while ((text = streamReader.ReadLine()) != null)
						{
							if (!string.IsNullOrEmpty(text))
							{
								MokouSave.SaveKeys.Add(text);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.Log("ReadMokouSave Catch : " + ex.ToString());
			}
		}
		public static void WriteMokouSave()
		{
			//Debug.Log("Writing ExpertPlus Characters...");
			try
			{
				if (!File.Exists(MokouSave.SavePath))
				{
					File.Create(MokouSave.SavePath);
				}
				using (StreamWriter streamWriter = new StreamWriter(MokouSave.SavePath))
				{
					foreach (string value in MokouSave.SaveKeys)
					{
						if (!string.IsNullOrEmpty(value))
						{
							streamWriter.WriteLine(value);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.Log("WriteMokouSave Catch : " + ex.ToString());
			}
		}
		public static List<GDECharacterData> FilterMokouSave(List<GDECharacterData> charDatas)
		{
			return charDatas.FindAll((GDECharacterData charData) => !MokouSave.SaveKeys.Contains(charData.Key));
		}
		public static HashSet<string> SaveKeys = new HashSet<string>();
		public static string SavePath;
	}
}
