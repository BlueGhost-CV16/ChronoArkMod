using BasicMethods;
using ChronoArkMod.ModData;
using ChronoArkMod;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.IO;
using UnityEngine;

namespace Koakuma
{
    [Serializable]
    [JsonObject]
    public class KoakumaSave
    {
        public List<string> NextRun_ItemKeys = new List<string>();
    }
    public class KoakumaSave_DataCtrl
    {
        public static void Save()
        {
            Debug.Log("----------------");
            Debug.Log("Start Save !");
            KoakumaSave KoakumaSave = LoadMyData();
            KoakumaSave.NextRun_ItemKeys.Clear();
            List<ItemBase> list = PartyInventory.InvenM.InventoryItems.FindAll((ItemBase a) => a != null && keepItemList.FindAll((string b) => a.itemkey == b).Count > 0);
            Debug.Log("Save Num = " + list.Count.ToString());
            foreach (ItemBase itemBase in list)
            {
                for (int i = 0; i < itemBase.StackCount; i++)
                {
                    KoakumaSave.NextRun_ItemKeys.Add(itemBase.itemkey);
                }
            }
            SaveMyData(KoakumaSave);
            //foreach (string item in KoakumaSave.NextRun_ItemKeys)
            //{
            //    Debug.Log(item);
            //}
        }
        public static List<string> keepItemList = new List<string>
        {
            "Item_Koakuma_SevenMagicStone"
        };
        // 执行存盘
        public static void SaveMyData(KoakumaSave needSaveObj)
        {
            Debug.Log("Start Save Data !");
            Debug.Log("----------------");
            ModInfo modInfo = ModManager.getModInfo("Koakuma");
            // 创建json存盘对象
            JsonData jsonData = new JsonData("KoakumaSaveJson");
            // 把要存盘的对象放进json存盘对象中
            jsonData.AddObject(needSaveObj);
            // 执行存盘，最后一个参数即是存到AppData文件夹/CustomJsonDatas/SteamWorkShopID/中的文件名字
            CustomDataManager.WriteJsonDataFile(modInfo, jsonData, "KoakumaSaveJson.json");
        }
        // 执行读取
        public static KoakumaSave LoadMyData()
        {
            ModInfo modInfo = ModManager.getModInfo("Koakuma");
            // 读取存盘数据，要注意最后一个参数要和写入的文件名保持一致
            JsonData jsonData = CustomDataManager.ReadJsonDataFile(modInfo, "KoakumaSaveJson.json");
            // 从存盘数据中取出之前存档的对象
            if (jsonData?.GetObject<KoakumaSave>() == null)
            {
                Debug.Log("----------------");
                Debug.Log("Save Find !");
                Debug.Log("----------------");
            }
            else
            {
                Debug.Log("----------------");
                Debug.Log("Save No Find !");
                Debug.Log("----------------");
            }
            return jsonData?.GetObject<KoakumaSave>() ?? new KoakumaSave();
            //}
            //else
            //{
            //    Debug.Log("No Save !");
            //    return new KoakumaSave();
            //}
        }
    }
}
