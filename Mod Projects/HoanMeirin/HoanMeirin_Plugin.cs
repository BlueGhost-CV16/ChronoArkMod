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
using Mono.Cecil;
using System.Reflection;
using System.Reflection.Emit;

namespace HoanMeirin
{
    public class HoanMeirin_Plugin : ChronoArkPlugin
    {
        [PluginConfig("HoanMeirin_Plugin", "BlueGhost", "1.0.0")]
        public override void Dispose()
        {
            harmony?.UnpatchSelf();
        }
        Harmony harmony;
        public override void Initialize()
        {
            harmony = new Harmony(GetGuid());
            harmony.PatchAll();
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
        private static List<string> CHAR_KEY = new List<string>()
        {
            "HoanMeirin"
        };
        public static bool SkillComparerPrefix(GameObject x, GameObject y, ref int __result)
        {
            SkillPrefab xSkillPrefab = x.GetComponent<SkillPrefab>();
            if (!HoanMeirin_Plugin.CHAR_KEY.Contains(xSkillPrefab.CharKey))
            {
                return true;
            }
            SkillPrefab ySkillPrefab = y.GetComponent<SkillPrefab>();
            if (xSkillPrefab.ClassNum < ySkillPrefab.ClassNum)
            {
                __result = -1;
            }
            else if (xSkillPrefab.ClassNum > ySkillPrefab.ClassNum)
            {
                __result = 1;
            }
            else
            {
                __result = String.Compare(xSkillPrefab.Data.Key, ySkillPrefab.Data.Key);
            }
            return false;
        }
        [Description("战斗播放语音，需要在LangSystem中写入和LangData一模一样的对话")]
        [HarmonyPatch(typeof(PrintText))]
        [HarmonyPatch("TextInput")]
        private class HoanMeirin_TextInput_Prefix
        {
            // Token: 0x06000107 RID: 263 RVA: 0x00005DE4 File Offset: 0x00003FE4
            [HarmonyPrefix]
            public static bool Prefix(PrintText __instance, string inText)
            {
                if (ModManager.getModInfo("HoanMeirin") != null && PlayData.TSavedata.Party.Find((Character a) => a.KeyData == "HoanMeirin") != null)
                {
                    ModLocalizationInfo HoanMeirinInfo = ModManager.getModInfo("HoanMeirin").localizationInfo;
                    foreach (string text in Dict_Sound.Keys)
                    {
                        if (inText == HoanMeirinInfo.SystemLocalizationUpdate(text))
                        {
                            HoanMeirin_PlaySound(Dict_Sound[text]);
                        }
                    }
                }
                return true;
            }
            private static void HoanMeirin_PlaySound(String text)
            {
                if (!HoanMeirin_SoundOn)
                {
                    PlaySoundResult PSR = MasterAudio.PlaySound(text);
                    PSR.ActingVariation.SoundFinished += BGMback;
                    HoanMeirin_SoundOn = true;
                    PSR = null;
                }
            }
            private static void BGMback()
            {
                HoanMeirin_SoundOn = false;
            }
            private static bool HoanMeirin_SoundOn = false;
            private static readonly Dictionary<string, string> Dict_Sound = new Dictionary<string, string>
            {
                {"Character/HoanMeirin_Text_Battle_AllyND_0", "HoanMeirin_Text_Battle_AllyND_0" },
                {"Character/HoanMeirin_Text_Battle_AllyND_1", "HoanMeirin_Text_Battle_AllyND_1" },
                {"Character/HoanMeirin_Text_Battle_Cri_0", "HoanMeirin_Text_Battle_Cri_0" },
                {"Character/HoanMeirin_Text_Battle_Cri_1", "HoanMeirin_Text_Battle_Cri_1" },
                {"Character/HoanMeirin_Text_Battle_Cri_2", "HoanMeirin_Text_Battle_Cri_2" },
                {"Character/HoanMeirin_Text_Battle_Healed_0", "HoanMeirin_Text_Battle_Healed_0" },
                {"Character/HoanMeirin_Text_Battle_Idle_0", "HoanMeirin_Text_Battle_Idle_0" },
                {"Character/HoanMeirin_Text_Battle_Kill_0", "HoanMeirin_Text_Battle_Kill_0" },
                {"Character/HoanMeirin_Text_Battle_Kill_1", "HoanMeirin_Text_Battle_Kill_1" },
                {"Character/HoanMeirin_Text_Battle_ND_0", "HoanMeirin_Text_Battle_ND_0" },
                {"Character/HoanMeirin_Text_Battle_ND_1", "HoanMeirin_Text_Battle_ND_1" },
                {"Character/HoanMeirin_Text_Battle_Start_0", "HoanMeirin_Text_Battle_Start_0" },
                {"Character/HoanMeirin_Text_Battle_Start_1", "HoanMeirin_Text_Battle_Start_1" },
                {"Character/HoanMeirin_Text_Battle_Start_2", "HoanMeirin_Text_Battle_Start_2" },
                {"Character/HoanMeirin_Text_Field_GetItem_0", "HoanMeirin_Text_Field_GetItem_0" },
                {"Character/HoanMeirin_Text_Field_Idle_0", "HoanMeirin_Text_Field_Idle_0" },
                {"Character/HoanMeirin_Text_Field_Idle_1", "HoanMeirin_Text_Field_Idle_1" },
                {"Character/HoanMeirin_Text_Field_Idle_2", "HoanMeirin_Text_Field_Idle_2" }
            };
        }

        [HarmonyPatch(typeof(MasterAudio))]
        [HarmonyPatch("PlaySound")]
        private class PlaySoundPrefix
        {
            private static bool? GetSceneHasMasterAudio()
            {
                Type typeFromHandle = typeof(MasterAudio);
                PropertyInfo property = typeFromHandle.GetProperty("SceneHasMasterAudio", BindingFlags.Static | BindingFlags.NonPublic);
                if (property != null)
                {
                    return (bool)property.GetValue(null, null);
                }
                return null;
            }
            private static PlaySoundResult CallPlaySoundAtVolume(string sType, float volumePercentage, Vector3 sourcePosition, double? timeToSchedulePlay, float? pitch = null, Transform sourceTrans = null, string variationName = null, bool attachToSource = false, float delaySoundTime = 0f, bool useVector3 = false, bool makePlaySoundResult = false, bool isChaining = false, bool isSingleSubscribedPlay = false, bool triggeredAsChildGroup = false)
            {
                Type typeFromHandle = typeof(MasterAudio);
                MethodInfo method = typeFromHandle.GetMethod("PlaySoundAtVolume", BindingFlags.Static | BindingFlags.NonPublic);
                if (method != null)
                {
                    return (PlaySoundResult)method.Invoke(null, new object[14]
                    {
                    sType, volumePercentage, sourcePosition, timeToSchedulePlay, pitch, sourceTrans, variationName, attachToSource, delaySoundTime, useVector3,
                    makePlaySoundResult, isChaining, isSingleSubscribedPlay, triggeredAsChildGroup
                    });
                }
                return null;
            }
            [HarmonyPrefix]
            public static bool Prefix(MasterAudio __instance, ref PlaySoundResult __result, string sType, float volumePercentage = 1f, float? pitch = null, float delaySoundTime = 0f, string variationName = null, double? timeToSchedulePlay = null, bool isChaining = false, bool isSingleSubscribedPlay = false)
            {
                bool? sceneHasMasterAudio = GetSceneHasMasterAudio();
                if (!sceneHasMasterAudio.HasValue || !sceneHasMasterAudio.Value)
                {
                    __result = null;
                }
                try
                {
                    if (MasterAudio.SoundsReady)
                    {
                        __result = CallPlaySoundAtVolume(sType, volumePercentage, Vector3.zero, timeToSchedulePlay, pitch, null, variationName, attachToSource: false, delaySoundTime, useVector3: false, makePlaySoundResult: true, isChaining, isSingleSubscribedPlay);
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError((object)("Error occurred while playing sound: " + ex.Message));
                    Debug.Log((object)"电脑该换了哥们，播个音频都能出问题");
                    __result = null;
                }
                return false;
            }
        }
    }
}