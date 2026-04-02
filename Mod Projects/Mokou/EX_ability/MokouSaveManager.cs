using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Mokou
{
    public class MokouSaveManager
    {
        public static MokouSaveManager instance
        {
            get
            {
                if (MokouSaveManager._instance == null)
                {
                    MokouSaveManager._instance = MokouSaveManager.Load();
                }
                return MokouSaveManager._instance;
            }
        }
        public void Save()
        {
            File.WriteAllText(MokouSaveManager.path, JsonConvert.SerializeObject(this));
        }
        public static string path
        {
            get
            {
                Directory.CreateDirectory(Path.Combine(Application.persistentDataPath, "Mokou"));
                return Path.Combine(Application.persistentDataPath, "Mokou", "MokouSave.json");
            }
        }
        public static MokouSaveManager Load()
        {
            string value = "";
            if (File.Exists(MokouSaveManager.path))
            {
                value = File.ReadAllText(MokouSaveManager.path);
            }
            MokouSaveManager result;
            if (!string.IsNullOrEmpty(value))
            {
                result = JsonConvert.DeserializeObject<MokouSaveManager>(value);
            }
            else
            {
                MokouSaveManager MokouSaveManager = new MokouSaveManager();
                MokouSaveManager.Save();
                result = MokouSaveManager;
            }
            return result;
        }
        public void KaguyaDia_Save()
        {
            if (!this.Kaguya_Dia)
            {
                this.Kaguya_Dia = true;
            }
            this.Save();
        }
        public static MokouSaveManager _instance;
        public bool Kaguya_Dia = false;
    }
}
