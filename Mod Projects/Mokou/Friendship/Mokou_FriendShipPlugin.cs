using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Reflection.Emit;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChronoArkMod.ModData.Settings;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using HarmonyLib;
using ChronoArkMod.ModData;
using ChronoArkMod.Template;
using DarkTonic.MasterAudio;
using UnityEngine;
using GameDataEditor;
using Spine.Unity;
using Dialogical;
using static ChronoArkMod.ModEditor.Console.ConsoleManager;
using UnityEngine.UI;

namespace Mokou
{
    [HarmonyPatch]
    public static class Mokou_FriendShipPlugin
    {
        [HarmonyPatch(typeof(ArkCode))]
        private class ArkCode_Plugin
        {
            [HarmonyPatch("Start")]
            [HarmonyPostfix]
            public static void ArkCode_Start_Patch(ArkCode __instance)
            {
                GameObject gameObject = Enumerable.FirstOrDefault<GameObject>(__instance.UnlockMainNPCList, (GameObject target) => target.name == "Mokou");
                if (gameObject == null)
                {
                    GameObject gameObject2 = __instance.UnlockMainNPCList[0];
                    gameObject = UnityEngine.Object.Instantiate<GameObject>(gameObject2, gameObject2.transform.parent);
                    GameObject gameObject3 = AddressableLoadManager.Instantiate(ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<GameObject>("mokou_character",
                          "Assets/Mokou/Animation/Mokou_Normal.prefab"), AddressableLoadManager.ManageType.Stage, gameObject.GetComponentInChildren<SkeletonAnimation>().transform.parent);
                    gameObject.GetComponentInChildren<SkeletonAnimation>().skeletonDataAsset = null;
                    gameObject.GetComponent<Dialogue>().tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(ModManager.getModInfo("Mokou").
                      assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Ark.asset"), AddressableLoadManager.ManageType.None);
                    //gameObject.transform.Find("EventObject").GetComponent<Dialogue>().tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(ModManager.getModInfo("Mokou")
                    //  .assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Ark.asset"), AddressableLoadManager.ManageType.None);
                    gameObject.transform.position = new Vector3(14.5f, 5f, 0);
                    //gameObject.transform.Find("Particle System").localScale = new Vector3(-1f, 1f, 1f);
                    gameObject.name = "Mokou";
                    __instance.UnlockMainNPCList.Add(gameObject);
                }
                gameObject.SetActive(true);
            }
        }
        [HarmonyPatch(typeof(RootStoryScript))]
        private class RootStoryScript_Plugin
        {
            [HarmonyPatch("PartySpine")]
            [HarmonyPrefix]
            public static bool RootStoryScript_PartySpine_Patch(RootStoryScript __instance, int Num, string KeyData)
            {
                if (KeyData == "Mokou")
                {
                    ModInfo modInfo = ModManager.getModInfo("Mokou");
                    string path = modInfo.assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Root.asset");
                    DialogueTree tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(path, AddressableLoadManager.ManageType.None);
                    GameObject gameObject = AddressableLoadManager.Instantiate(ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<GameObject>("mokou_character",
                          "Assets/Mokou/Animation/Mokou_Normal.prefab"), AddressableLoadManager.ManageType.Stage, __instance.PartyMember_SK[Num].transform.parent);
                    gameObject.name = "Mokou";
                    if (Num <= 1)
                    {
                        gameObject.transform.localScale = new Vector3(-1f, 1f, 1f);
                    }
                    SaveManager.NowData.statistics.GetCharData(KeyData);
                    __instance.PartyMember_SK[Num].skeletonDataAsset = null;
                    __instance.PartyMember_EO[Num].TargetEvent.AddListener(delegate ()
                    {
                        __instance.CallSkipNotice();
                    });
                    __instance.PartyMember_Dial[Num].tree = tree;
                    __instance.PartyMember_Dial[Num].DialogueEnd.AddListener(delegate ()
                    {
                        __instance.DialogueEndDel();
                    });
                    //gameObject.transform.Find("EventObject").GetComponent<EventObject>().TargetEvent.AddListener(delegate ()
                    //{
                    //    __instance.CallSkipNotice();
                    //});
                    //gameObject.transform.Find("EventObject").GetComponent<Dialogue>().tree = tree;
                    //gameObject.transform.Find("EventObject").GetComponent<Dialogue>().DialogueEnd.AddListener(delegate ()
                    //{
                    //    __instance.DialogueEndDel();
                    //});
                    __instance.PartyMember[Num].gameObject.SetActive(true);
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }
        [HarmonyPatch(typeof(ClockTowerMap))]
        private class ClockTowerMap_Plugin
        {
            [HarmonyPatch("PartySpine")]
            [HarmonyPrefix]
            public static bool ClockTowerMap_PartySpine_Patch(ClockTowerMap __instance, int Num, string KeyData)
            {
                if (KeyData == "Mokou")
                {
                    ModInfo modInfo = ModManager.getModInfo("Mokou");
                    string path = modInfo.assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_ClockTower.asset");
                    DialogueTree tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(path, AddressableLoadManager.ManageType.None);
                    GameObject gameObject = AddressableLoadManager.Instantiate(ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<GameObject>("mokou_character",
                          "Assets/Mokou/Animation/Mokou_Normal.prefab"), AddressableLoadManager.ManageType.Stage, __instance.PartyMember_SK[Num].transform.parent);
                    gameObject.name = "Mokou";
                    gameObject.transform.localScale = new Vector3(-1f, 1f, 1f);
                    __instance.PartyMember_SK[Num].skeletonDataAsset = null;
                    __instance.PartyMember_SK[Num].gameObject.SetActive(false);
                    __instance.PartyMember_Dial[Num].tree = tree;
                    //if (Num >= 2)
                    //{
                    //}
                    //gameObject.transform.Find("EventObject").GetComponent<Dialogue>().tree = tree;
                    __instance.PartyMember[Num].gameObject.SetActive(true);
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }
        [HarmonyPatch(typeof(KingRoomScript))]
        private class KingRoomScript_Plugin
        {
            [HarmonyPatch("PartySpine")]
            [HarmonyPrefix]
            public static bool KingRoomScript_PartySpine_Patch(KingRoomScript __instance, int Num, string KeyData)
            {
                if (KeyData == "Mokou")
                {
                    ModInfo modInfo = ModManager.getModInfo("Mokou");
                    string path = modInfo.assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_KingRoom.asset");
                    DialogueTree tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(path, AddressableLoadManager.ManageType.None);
                    GameObject gameObject = AddressableLoadManager.Instantiate(ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<GameObject>("mokou_character",
                          "Assets/Mokou/Animation/Mokou_Normal.prefab"), AddressableLoadManager.ManageType.Stage, __instance.PartyMember_SK[Num].transform.parent);
                    gameObject.name = "Mokou";
                    __instance.PartyMember_SK[Num].skeletonDataAsset = null;
                    __instance.PartyMember_SK[Num].gameObject.SetActive(false);
                    __instance.PartyMember_Dial[Num].tree = tree;
                    //if (Num >= 2)
                    //{
                    //gameObject.transform.localScale = new Vector3(-1f, 0, 0);
                    //}
                    //gameObject.transform.Find("EventObject").GetComponent<Dialogue>().tree = tree;
                    __instance.PartyMember[Num].gameObject.SetActive(true);
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }
        [HarmonyPatch(typeof(MasterSDMap))]
        private class MasterSDMap_Plugin
        {
            [HarmonyPatch("PartySpine")]
            [HarmonyPrefix]
            public static bool MasterSDMap_PartySpine_Patch(MasterSDMap __instance, int Num, string KeyData)
            {
                if (KeyData == "Mokou")
                {
                    Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(KeyData);
                    ModInfo modInfo = ModManager.getModInfo("Mokou");
                    GameObject gameObject = AddressableLoadManager.Instantiate(ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<GameObject>("mokou_character",
                          "Assets/Mokou/Animation/Mokou_Normal.prefab"), AddressableLoadManager.ManageType.Stage, __instance.PartyMember_SK[Num].transform.parent);
                    gameObject.name = "Mokou";
                    __instance.PartyMember_SK[Num].skeletonDataAsset = null;
                    __instance.PartyMember_SK[Num].gameObject.SetActive(false);
                    if (__instance.CheckCrimsonDialogue(KeyData) || !MokouSaveManager.instance.Kaguya_Dia)
                    {
                        string path = modInfo.assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Lv4_Failed.asset");
                        DialogueTree tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(path, AddressableLoadManager.ManageType.None);
                        __instance.PartyMember_Dial[Num].tree = tree;
                        __instance.PartyMember_DialEnd[Num].tree = tree;
                        __instance.PartyTalkMark[Num].SetActive(false);
                    }
                    else
                    {
                        string path = modInfo.assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Lv4.asset");
                        string path2 = modInfo.assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Lv4_Simple.asset");
                        DialogueTree tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(path, AddressableLoadManager.ManageType.None);
                        DialogueTree tree2 = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(path2, AddressableLoadManager.ManageType.None);
                        __instance.PartyMember_Dial[Num].tree = tree;
                        __instance.PartyMember_Dial[Num].IsSkip = true;
                        __instance.PartyMember_Dial[Num].DialogueEnd.AddListener(delegate ()
                        {
                            __instance.PartyTalkMark[Num].SetActive(false);
                            //Traverse.Create(__instance).Field("LevelCheck_FriendShip").SetValue(KeyData);
                            UIManager.InstantiateActiveAddressable(UIManager.inst.CompleteUI, AddressableLoadManager.ManageType.Stage).
                              GetComponent<FriendShipCompleteUI>().MaxLevel("Mokou");
                            PlayData.IsSkip = false;
                        });
                        __instance.PartyMember_DialEnd[Num].tree = tree2;
                        __instance.PartyTalkMark[Num].SetActive(charData.FriendshipLV != 4);
                    }
                    __instance.PartyMember[Num].gameObject.SetActive(true);
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }
        [HarmonyPatch(typeof(MasterSDMap2))]
        private class MasterSDMap2_Plugin
        {
            [HarmonyPatch("PartySpine")]
            [HarmonyPrefix]
            public static bool MasterSDMap2_PartySpine_Patch(MasterSDMap2 __instance, int Num, string KeyData)
            {
                if (KeyData == "Mokou")
                {
                    //Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(KeyData);
                    ModInfo modInfo = ModManager.getModInfo("Mokou");
                    GameObject gameObject = AddressableLoadManager.Instantiate(ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<GameObject>("mokou_character",
                          "Assets/Mokou/Animation/Mokou_Normal.prefab"), AddressableLoadManager.ManageType.Stage, __instance.PartyMember_SK[Num].transform.parent);
                    gameObject.name = "Mokou";
                    __instance.PartyMember_SK[Num].skeletonDataAsset = null;
                    __instance.PartyMember_SK[Num].gameObject.SetActive(false);
                    string path = "";
                    if (__instance.CheckCrimsonDialogue(KeyData) || !MokouSaveManager.instance.Kaguya_Dia)
                    {
                        path = modInfo.assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Lv4_Failed.asset");
                    }
                    else
                    {
                        path = modInfo.assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Master_Simple.asset");
                    }
                    DialogueTree tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(path, AddressableLoadManager.ManageType.None);
                    __instance.PartyMember_Dial[Num].tree = tree;
                    __instance.PartyMember[Num].gameObject.SetActive(true);
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }
        [HarmonyPatch(typeof(MasterSDMap3))]
        private class MasterSDMap3_Plugin
        {
            [HarmonyPatch("PartySpine")]
            [HarmonyPrefix]
            public static bool MasterSDMap3_PartySpine_Patch(MasterSDMap3 __instance, int Num, string KeyData)
            {
                if (KeyData == "Mokou")
                {
                    Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(KeyData);
                    ModInfo modInfo = ModManager.getModInfo("Mokou");
                    GameObject gameObject = AddressableLoadManager.Instantiate(ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<GameObject>("mokou_character",
                          "Assets/Mokou/Animation/Mokou_Normal.prefab"), AddressableLoadManager.ManageType.Stage, __instance.PartyMember_SK[Num].transform.parent);
                    gameObject.name = "Mokou";
                    __instance.PartyMember_SK[Num].skeletonDataAsset = null;
                    __instance.PartyMember_SK[Num].gameObject.SetActive(false);
                    string path = "";
                    if (__instance.CheckCrimsonDialogue(KeyData) || !MokouSaveManager.instance.Kaguya_Dia)
                    {
                        path = modInfo.assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Lv4_Failed.asset");
                        DialogueTree tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(path, AddressableLoadManager.ManageType.None);
                        __instance.PartyMember_Dial[Num].tree = tree;
                        __instance.PartyMember_Dial[Num].ParameterStr = new GDECharacterData(KeyData).name;
                        __instance.PartyMember_Dial[Num].DialogueEnd.RemoveAllListeners();
                    }
                    else
                    {
                        path = modInfo.assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Master.asset");
                        DialogueTree tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(path, AddressableLoadManager.ManageType.None);
                        __instance.PartyMember_Dial[Num].tree = tree;
                        __instance.PartyMember_Dial[Num].IsSkip = true;
                        __instance.PartyMember_Dial[Num].DialogueEnd.AddListener(delegate ()
                        {
                            PlayData.IsSkip = false;
                        });
                    }
                    __instance.PartyMember[Num].gameObject.SetActive(true);
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }
    }
}
