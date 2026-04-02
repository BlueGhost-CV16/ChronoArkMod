using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using GameDataEditor;
using I2.Loc;
using DarkTonic.MasterAudio;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using Debug = UnityEngine.Debug;
using ChronoArkMod.ModData;
using HarmonyLib;
namespace Komachi
{
    public class Komachi_Plugin: ChronoArkPlugin
    {
        [PluginConfig("Komachi_Plugin", "BlueGhost", "1.0.0")]
        public override void Dispose()
        {
            harmony?.UnpatchSelf();
        }
        Harmony harmony;
        public override void Initialize()
        {
            this.harmony = new Harmony(GetGuid());
            this.harmony.PatchAll();
            var skillComparerOriginal = AccessTools.TypeByName("SkillComparer").GetMethod("Compare");
            var skillComparerPrefix = typeof(Komachi_Plugin).GetMethod("SkillComparerPrefix");
            this.harmony.Patch(skillComparerOriginal, new HarmonyMethod(skillComparerPrefix), null);
        }
        public override void OnModLoaded()
        {
            base.OnModLoaded();
            this.OnModSettingUpdate();
        }
        public override void OnModSettingUpdate()
        {
            base.OnModSettingUpdate();
            ModInfo modInfo = ModManager.getModInfo(base.ModId);
        }
        [Description("图鉴技能顺序排序")]
        private static readonly List<string> CHAR_KEY = new List<string>()
        {
            "Komachi"
        };
        public static bool SkillComparerPrefix(GameObject x, GameObject y, ref int __result)
        {
            SkillPrefab xSkillPrefab = x?.GetComponent<SkillPrefab>();
            if (!Komachi_Plugin.CHAR_KEY.Contains(xSkillPrefab.CharKey))
            {
                return true;
            }
            SkillPrefab ySkillPrefab = y?.GetComponent<SkillPrefab>();
            if (xSkillPrefab?.ClassNum < ySkillPrefab?.ClassNum)
            {
                __result = -1;
            }
            else if (xSkillPrefab?.ClassNum > ySkillPrefab?.ClassNum)
            {
                __result = 1;
            }
            else
            {
                __result = String.Compare(xSkillPrefab?.Data?.Key, ySkillPrefab?.Data?.Key);
            }
            return false;
        }
        [Description("更改buff层数处的字体")]
        [HarmonyPatch(typeof(BuffObject))]
        public class Komachi_BuffObjectPlugin
        {
            [HarmonyPatch("Update")]
            [HarmonyPostfix]
            public static void Komachi_UpdatePatch(BuffObject __instance)
            {
                if (__instance.MyBuff != null && __instance.MyBuff is IP_BuffObject_Updata_Komachi iP_BuffObject_Updata_Komachi)
                {
                    iP_BuffObject_Updata_Komachi.BuffObject_Updata(__instance);
                }
            }
        }
        [Description("解除减益的时点")]
        [HarmonyPatch(typeof(Buff))]
        public class Komachi_BuffPlugin
        {
            [Description("过回合解除减益的时点")]
            [HarmonyPatch("TurnUpdate")]
            [HarmonyPrefix]
            public static void Komachi_TurnUpdatePatch(Buff __instance)
            {
                if (__instance.BuffIcon == null || !__instance.BuffIcon.activeInHierarchy || !__instance.BuffData.Debuff)
                {
                    return;
                }
                for (int i = 0; i < __instance.StackInfo.Count; i++)
                {
                    if (__instance.StackInfo[i].RemainTime == 1)
                    {
                        //Debug.Log("TurnUpdate");
                        foreach (IP_DeBuffStackDestroy_Komachi ip in BattleSystem.instance.IReturn<IP_DeBuffStackDestroy_Komachi>())
                        {
                            ip?.DeBuffStackDestroy(__instance.BChar, __instance);
                            //if (ip != null)
                            //{
                            //    Debug.Log("TurnUpdate IP");
                            //}
                        }
                    }
                }
            }
            [Description("SelfStackDestroy解除减益的时点")]
            [HarmonyPatch("SelfStackDestroy")]
            [HarmonyPrefix]
            public static void Komachi_SelfStackDestroyPatch(Buff __instance)
            {
                if (__instance.BuffIcon == null || !__instance.BuffIcon.activeInHierarchy || !__instance.BuffData.Debuff)
                {
                    return;
                }
                //Debug.Log("SelfStackDestroy");
                foreach (IP_DeBuffStackDestroy_Komachi ip in BattleSystem.instance.IReturn<IP_DeBuffStackDestroy_Komachi>())
                {
                    ip?.DeBuffStackDestroy(__instance.BChar, __instance);
                    //if (ip != null)
                    //{
                    //    Debug.Log("SelfStackDestroy IP");
                    //}
                }
            }
            //[Description("SelfDestroy解除减益的时点")]
            //[HarmonyPatch("_SelfDestroy_Delete")]
            //[HarmonyPostfix]
            //public static void Komachi_SelfDestroyPatch(ref IEnumerator __result, Buff __instance)
            //{
            //    __result = _SelfDestroy(__result);
            //    IEnumerator _SelfDestroy(IEnumerator origin)
            //    {
            //        if (BattleSystem.instance == null || __instance.BuffIcon == null || !__instance.BuffIcon.activeInHierarchy || !__instance.BuffData.Debuff)
            //        {
            //            yield return origin;
            //            yield break;
            //        }
            //        //if (BattleSystem.instance != null)
            //        //{
            //            for (int i = 0; i < __instance.StackNum; i++)
            //            {
            //                Debug.Log("SelfDestroy");
            //                foreach (IP_DeBuffStackDestroy_Komachi ip in BattleSystem.instance.IReturn<IP_DeBuffStackDestroy_Komachi>())
            //                {
            //                    ip?.DeBuffStackDestroy(__instance.BChar, __instance);
            //                    if (ip != null)
            //                    {
            //                        Debug.Log("SelfDestroy IP");
            //                    }
            //                }
            //            }
            //        //}
            //        yield return origin;
            //    }
            //}
            [Description("SelfDestroy解除减益的时点")]
            [HarmonyPatch("SetDestroyBuffTrue")]
            [HarmonyPostfix]
            public static void Komachi_SelfDestroyPatch(Buff __instance, bool Fast)
            {
                if (__instance.BuffIcon == null || !__instance.BuffIcon.activeInHierarchy || !__instance.BuffData.Debuff)
                {
                    return;
                }
                if (BattleSystem.instance != null)
                {
                    //Debug.Log("SelfDestroy");
                    for (int i = 0; i < __instance.StackNum; i++)
                    {
                        foreach (IP_DeBuffStackDestroy_Komachi ip in BattleSystem.instance.IReturn<IP_DeBuffStackDestroy_Komachi>())
                        {
                            ip?.DeBuffStackDestroy(__instance.BChar, __instance);
                            if (ip != null)
                            {
                                Debug.Log("SelfDestroy IP");
                            }
                        }
                    }
                }
            }
        }
        //[Description("解决倒计时技能的ireturn问题")]
        //[HarmonyPatch(typeof(Buff))]
        //public class Komachi_BuffPlugin
        //{
        //
        //}
    }
}