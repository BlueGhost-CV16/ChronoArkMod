using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection.Emit;
using Youmu;
using GameDataEditor;
using TileTypes;
using UnityEngine;
using UnityEngine.AddressableAssets;
using ChronoArkMod.ModData.Settings;
using ChronoArkMod;
using System.Collections;

namespace Youmu
{
    [HarmonyPatch]
    public static class Yuyuko_StagePlugin
    {
        //private static List<string> SpecialMaps = new List<string>();
        public static bool IsCamp => IsCampKey(StageSystem.instance?.StageData?.Key);
        [HarmonyPostfix]
        [HarmonyPatch(typeof(FieldSystem), "StageStart")]
        private static void StageStartPostfix()
        {
            //Debug.Log("检测荒野mod是否启用" + ModManager.IsModEnabled("CrimsonFullMap"));
            if (!ModManager.IsModEnabled("CrimsonFullMap") && !IsCamp && PlayData.TSavedata.StageNum == 3 && StageSystem.instance?.StageData?.Key == GDEItemKeys.Stage_Stage_Crimson &&
              !ModManager.getModInfo("Youmu").GetSetting<ToggleSetting>("Yuyuko_Boss").Value)
            {
                MapTile mapTile = StageSystem.instance.Map.EventTileList.Find((MapTile tile) => tile.Info.Type is Start);
                if (mapTile != null)
                {
                    GameObject tileObject = mapTile.TileObject;
                    CreateEventObject("Event_SaigyouAyakash", tileObject.transform, new Vector3(48f, 4.5f, 0f), 0.4f);
                }
            }
        }
        [HarmonyPostfix]
        [HarmonyPatch(typeof(EventObject), "_ReturnMap")]
        private static IEnumerator EventDeleteTranspiler(IEnumerator result)
        {
            bool change = IsCamp || SpecialMaps.Contains(FieldSystem.instance.NowMap.MapName);
            while (result.MoveNext())
            {
                if (change)
                {
                    FieldSystem.instance.MainMiniMap.gameObject.SetActive(false);
                }
                yield return result.Current;
            }
            yield break;
        }
        [HarmonyTranspiler]
        [HarmonyPatch(typeof(RandomEventUI), "EventInit")]
        private static IEnumerable<CodeInstruction> EventImageTranspiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (CodeInstruction instruction in instructions)
            {
                if (instruction.Is(OpCodes.Ldfld, AccessTools.Field(typeof(TempSaveData), "StageNum")))
                {
                    instruction.opcode = OpCodes.Call;
                    instruction.operand = AccessTools.Method(typeof(Yuyuko_StagePlugin), "CampStageNum");
                }
                else if (instruction.Is(OpCodes.Call, AccessTools.Method(typeof(Type), "GetType", new Type[1] { typeof(string) })))
                {
                    instruction.operand = AccessTools.Method(typeof(Yuyuko_StagePlugin), "GetMainAssemblyType");
                }
                yield return instruction;
            }
        }
        private static Type GetMainAssemblyType(string name)
        {
            return typeof(SaveManager).Assembly.GetType(name) ?? Type.GetType(name);
        }
        public static bool IsCampKey(string key)
        {
            return key == GDEItemKeys.Stage_Stage_Camp || key == GDEItemKeys.Stage_Stage2_Camp || key == GDEItemKeys.Stage_Stage3_Camp;
        }
        public static int CampStageNum(this TempSaveData save)
        {
            if (save.StageNum > 4)
            {
                return 4;
            }
            return save.StageNum - (IsCamp ? 1 : 0);
        }
        public static GameObject CreateEventObject(string RE_Key, Transform parent, Vector3 position, float scale = 1f)
        {
            GDERandomEventData eventData = new GDERandomEventData(RE_Key);
            AssetReference randomEventMainObject_S = StageSystem.instance.RandomEventMainObject_S1;
            GameObject mainObject = AddressableLoadManager.Instantiate(randomEventMainObject_S, AddressableLoadManager.ManageType.Stage, position, parent);
            mainObject = RDEventChange(mainObject, eventData);
            mainObject.transform.SetParent(parent);
            mainObject.transform.localPosition = position;
            Transform transform = mainObject.transform;
            transform.localScale *= scale;
            return mainObject;
        }
        public static GameObject RDEventChange(GameObject MainObject, GDERandomEventData EventData)
        {
            if ((UnityEngine.Object)(object)MainObject != (UnityEngine.Object)null)
            {
                Transform parent = MainObject.transform.parent;
                MainObject.gameObject.GetComponent<RandomEventObject>()?.TurnToSmoke();
                GameObject val = UnityEngine.Object.Instantiate<GameObject>(StageSystem.instance.RandomEventChangedMainObject, Vector3.zero, Quaternion.identity, parent);
                GameObject val2 = null;
                if (PlayData.TSavedata.CampStageNum() == 0 || PlayData.TSavedata.CampStageNum() == 1)
                {
                    if (string.IsNullOrEmpty(EventData.EventFieldObject_Path))
                    {
                        val2 = AddressableLoadManager.Instantiate("Assets/ModTheArk/ModEditorV2/RandomEvent/EventObjectPrefab.prefab", AddressableLoadManager.ManageType.Stage, Vector3.zero, Quaternion.identity, val.transform);
                        AddressableLoadManager.LoadAsyncAction(EventData.MainImage_Path, AddressableLoadManager.ManageType.Stage, val2.GetComponentInChildren<SpriteRenderer>());
                    }
                    else
                    {
                        val2 = AddressableLoadManager.Instantiate(EventData.EventFieldObject_Path, AddressableLoadManager.ManageType.Stage, Vector3.zero, Quaternion.identity, val.transform);
                    }
                }
                if (PlayData.TSavedata.CampStageNum() == 2 || PlayData.TSavedata.CampStageNum() == 3)
                {
                    if (string.IsNullOrEmpty(EventData.EventFieldObject_2Stage_Path))
                    {
                        val2 = AddressableLoadManager.Instantiate("Assets/ModTheArk/ModEditorV2/RandomEvent/EventObjectPrefab.prefab", AddressableLoadManager.ManageType.Stage, Vector3.zero, Quaternion.identity, val.transform);
                        AddressableLoadManager.LoadAsyncAction(EventData.MainImage_2Stage_Path, AddressableLoadManager.ManageType.Stage, val2.GetComponentInChildren<SpriteRenderer>());
                    }
                    else
                    {
                        val2 = AddressableLoadManager.Instantiate(EventData.EventFieldObject_2Stage_Path, AddressableLoadManager.ManageType.Stage, Vector3.zero, Quaternion.identity, val.transform);
                    }
                }
                if (PlayData.TSavedata.CampStageNum() == 4)
                {
                    if (string.IsNullOrEmpty(EventData.EventFieldObject_3Stage_Path))
                    {
                        val2 = AddressableLoadManager.Instantiate("Assets/ModTheArk/ModEditorV2/RandomEvent/EventObjectPrefab.prefab", AddressableLoadManager.ManageType.Stage, Vector3.zero, Quaternion.identity, val.transform);
                        AddressableLoadManager.LoadAsyncAction(EventData.MainImage_3Stage_Path, AddressableLoadManager.ManageType.Stage, val2.GetComponentInChildren<SpriteRenderer>());
                    }
                    else
                    {
                        val2 = AddressableLoadManager.Instantiate(EventData.EventFieldObject_3Stage_Path, AddressableLoadManager.ManageType.Stage, Vector3.zero, Quaternion.identity, val.transform);
                    }
                }
                RandomEvent_Changed component = val.GetComponent<RandomEvent_Changed>();
                component.Init();
                component.Save.EventString = EventData.Key;
                val.transform.localPosition = Vector3.zero;
                val2.transform.localPosition = Vector3.zero;
                component.MyEventObj.Start();
                component.MyEventObj.MainBaseEventObject.MainSaveData = component.MainSaveData;
                return val;
            }
            return null;
        }
        private static List<string> SpecialMaps = new List<string>();
    }
}
