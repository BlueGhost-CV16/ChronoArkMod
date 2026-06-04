using ChronoArkMod;
using Dialogical;
using HarmonyLib;
using Spine.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Koakuma
{
    public static class Koakuma_FriendShipPlugin
    {
        [HarmonyPatch(typeof(ArkCode))]
        private class ArkCode_Plugin
        {
            [HarmonyPatch("Start")]
            [HarmonyPostfix]
            public static void ArkCode_Start_Patch(ArkCode __instance)
            {
                GameObject gameObject = Enumerable.FirstOrDefault<GameObject>(__instance.UnlockMainNPCList, (GameObject target) => target.name == "Koakuma");
                if (gameObject == null)
                {
                    GameObject gameObject2 = __instance.UnlockMainNPCList[0];
                    gameObject = UnityEngine.Object.Instantiate<GameObject>(gameObject2, gameObject2.transform.parent);
                    gameObject.GetComponentInChildren<SkeletonAnimation>().skeletonDataAsset = AddressableLoadManager.LoadAsyncCompletion<SkeletonDataAsset>(
                      ModManager.getModInfo("Koakuma").assetInfo.ObjectFromAsset<SkeletonDataAsset>("koakumaunityassetbundle",
                      "Assets/ModAssets/Koakuma_City/koakuma_SkeletonData.asset"), AddressableLoadManager.ManageType.None);
                    gameObject.GetComponentInChildren<SkeletonAnimation>().Initialize(true);
                    gameObject.GetComponentInChildren<SkeletonAnimation>().AnimationName = "Idle";
                    //gameObject.GetComponentInChildren<SkeletonAnimation>()?.AnimationState?.SetAnimation(2, "Idle", true);
                    //gameObject.GetComponentInChildren<SkeletonAnimation>().loop = true;
                    gameObject.GetComponent<Dialogue>().tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(
                        ModManager.getModInfo("Koakuma").assetInfo.ObjectFromAsset<DialogueTree>(
                            "koakumaunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Koakuma_Ark.asset"),
                        AddressableLoadManager.ManageType.None);
                    gameObject.transform.position = new Vector3(-2.55f, 6.85f, 0);
                    gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
                    gameObject.name = "Koakuma";
                    __instance.UnlockMainNPCList.Add(gameObject);
                }
                gameObject.SetActive(true);
            }
        }
    }
}
