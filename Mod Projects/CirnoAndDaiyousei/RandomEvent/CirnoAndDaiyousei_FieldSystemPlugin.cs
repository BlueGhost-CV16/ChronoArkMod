using ChronoArkMod;
using Dialogical;
using GameDataEditor;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UnityEngine;

namespace CirnoAndDaiyousei
{
    [HarmonyPatch(typeof(FieldSystem))]
    public static class FiledSystemPatch
    {
        [HarmonyPatch("StageStart")]
        [HarmonyPostfix]
        public static void StageStartPostfix(FieldSystem __instance, string StageKey)
        {
            LettyWhiterockBossBattle customValue = PlayData.TSavedata.GetCustomValue<LettyWhiterockBossBattle>();
            if (customValue != null && customValue.LettyWhiterockBattle && PlayData.TSavedata.StageNum == 5)
            {
                string a = StageSystem.instance?.StageData?.Key;
                if (a == GDEItemKeys.Stage_Stage3_Camp || StageKey == GDEItemKeys.Stage_Stage3_Camp)
                {
                    GameObject gameObject = AddressableLoadManager.Instantiate(ModManager.getModInfo("CirnoAndDaiyousei").assetInfo.ObjectFromAsset<GameObject>("Letty_event",
                      "Assets/Letty/LettyEvent.prefab"), AddressableLoadManager.ManageType.Stage, StageSystem.instance.StageMapObject.transform);
                    gameObject.name = "LettyWhiterockEvent";
                    gameObject.transform.position = new Vector3(22f, 9.5f, 0f);
                    gameObject.transform.Find("EventObject").GetComponent<Dialogue>().tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(ModManager.getModInfo("CirnoAndDaiyousei")
                      .assetInfo.ObjectFromAsset<DialogueTree>("cirnoanddaiyouseiunityassetbundle", "Assets/ModAssets/ModDialogues/CirnoAndDaiyousei_LettyEvent.asset"), AddressableLoadManager.ManageType.None);
                    gameObject.transform.Find("EventObject").gameObject.AddComponent<LettyWhiterockBossEvent>();
                    gameObject.transform.Find("EventObject").gameObject.GetComponent<LettyWhiterockBossEvent>().LettyWhiterockEvent = gameObject;
                }
            }
        }
    }
}
