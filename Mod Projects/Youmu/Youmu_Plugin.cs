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
using TileTypes;
using UnityEngine.AddressableAssets;
using ChronoArkMod.ModData.Settings;

namespace Youmu
{
    public class Youmu_Plugin: ChronoArkPlugin
    {
        [PluginConfig("Youmu_Plugin", "BlueGhost", "1.0.0")]
        public override void Dispose()
        {
            harmony?.UnpatchSelf();
        }
        Harmony harmony;
        public override void Initialize()
        {
            this.harmony = new Harmony(GetGuid());
            this.harmony.PatchAll();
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
        [Description("战斗播放语音，需要在LangSystem中写入和LangData一模一样的对话")]
        [HarmonyPatch(typeof(PrintText))]
        [HarmonyPatch("TextInput")]
        private class Youmu_TextInput_Prefix
        {
            // Token: 0x06000107 RID: 263 RVA: 0x00005DE4 File Offset: 0x00003FE4
            [HarmonyPrefix]
            public static bool Prefix(PrintText __instance, string inText)
            {
                if (ModManager.getModInfo("Youmu") != null && PlayData.TSavedata.Party.Find((Character a) => a.KeyData == "Youmu") != null)
                {
                    ModLocalizationInfo YoumuInfo = ModManager.getModInfo("Youmu").localizationInfo;
                    //if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_AllyND_0")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_AllyND_0");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_AllyND_1")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_AllyND_1");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_AllyND_2")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_AllyND_2");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Cri_0")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_Cri_0");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Cri_1")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_Cri_1");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Cri_2")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_Cri_2");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Healed_0")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_Healed_0");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Healed_1")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_Healed_1");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Idle_0")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_Idle_0");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Kill_0")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_Kill_0");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_ND_0")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_ND_0");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_ND_1")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_ND_1");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_ND_2")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_ND_2");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_ND_3")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_ND_3");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Start_0")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_Start_0");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Start_1")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_Start_1");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Start_2")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Battle_Start_2");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Field_GetItem_0")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Field_GetItem_0");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Field_Idle_0")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Field_Idle_0");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Field_Idle_1")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Field_Idle_1");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_Field_Potion_P_0")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_Field_Potion_P_0");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_PharosLeader_0")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_PharosLeader_0");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_PharosLeader_1")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_PharosLeader_1");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_Text_PharosLeader_2")))
                    //{
                    //    Youmu_PlaySound("Youmu_Text_PharosLeader_2");
                    //}
                    //else if (inText.Contains(ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Character/Youmu_CampSelectWord")))
                    //{
                    //    Youmu_PlaySound("Youmu_CampSelectWord");
                    //}
                    //switch (inText)
                    //{
                    //    case string _ when inText.Contains(YoumuInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_AllyND_0")):
                    //        Youmu_PlaySound("Youmu_Text_Battle_AllyND_0");
                    //        break;
                    //    case string _ when inText.Contains(YoumuInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_AllyND_1")):
                    //        Youmu_PlaySound("Youmu_Text_Battle_AllyND_1");
                    //        break;
                    //    case string _ when inText.Contains(YoumuInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_AllyND_2")):
                    //        Youmu_PlaySound("Youmu_Text_Battle_AllyND_2");
                    //        break;
                    //    case string _ when inText.Contains(YoumuInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Cri_0")):
                    //        Youmu_PlaySound("Youmu_Text_Battle_Cri_0");
                    //        break;
                    //    case string _ when inText.Contains(YoumuInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Cri_1")):
                    //        Youmu_PlaySound("Youmu_Text_Battle_Cri_1");
                    //        break;
                    //    case string _ when inText.Contains(YoumuInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Cri_2")):
                    //        Youmu_PlaySound("Youmu_Text_Battle_Cri_2");
                    //        break;
                    //    case string _ when inText.Contains(YoumuInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Healed_0")):
                    //        Youmu_PlaySound("Youmu_Text_Battle_Healed_0");
                    //        break;
                    //    case string _ when inText.Contains(YoumuInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Healed_1")):
                    //        Youmu_PlaySound("Youmu_Text_Battle_Healed_1");
                    //        break;
                    //    case string _ when inText.Contains(YoumuInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Idle_0")):
                    //        Youmu_PlaySound("Youmu_Text_Battle_Idle_0");
                    //        break;
                    //    case string _ when inText.Contains(YoumuInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_Kill_0")):
                    //        Youmu_PlaySound("Youmu_Text_Battle_Kill_0");
                    //        break;
                    //    case string _ when inText.Contains(YoumuInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_ND_0")):
                    //        Youmu_PlaySound("Youmu_Text_Battle_ND_0");
                    //        break;
                    //    case string _ when inText.Contains(YoumuInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_ND_1")):
                    //        Youmu_PlaySound("Youmu_Text_Battle_ND_1");
                    //        break;
                    //    case string _ when inText.Contains(YoumuInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_ND_2")):
                    //        Youmu_PlaySound("Youmu_Text_Battle_ND_2");
                    //        break;
                    //    case string _ when inText.Contains(YoumuInfo.SystemLocalizationUpdate("Character/Youmu_Text_Battle_ND_3")):
                    //        Youmu_PlaySound("Youmu_Text_Battle_ND_3");
                    //        break;
                    //}
                    //if (Dict_Sound.TryGetValue(inText, out string text))
                    //{
                    //    Youmu_PlaySound(text);
                    //}
                    foreach (string text in Dict_Sound.Keys)
                    {
                        if (inText == YoumuInfo.SystemLocalizationUpdate(text))
                        {
                            Youmu_PlaySound(Dict_Sound[text]);
                        }
                    }
                }
                return true;
            }
            private static void Youmu_PlaySound(String text)
            {
                if (!Youmu_SoundOn)
                {
                    PlaySoundResult PSR = MasterAudio.PlaySound(text);
                    PSR.ActingVariation.SoundFinished += BGMback;
                    Youmu_SoundOn = true;
                    PSR = null;
                }
            }
            private static void BGMback()
            {
                Youmu_SoundOn = false;
            }
            private static bool Youmu_SoundOn;
            private static readonly Dictionary<string, string> Dict_Sound = new Dictionary<string, string>
            {
                {"Character/Youmu_Text_Battle_AllyND_0", "Youmu_Text_Battle_AllyND_0" },
                {"Character/Youmu_Text_Battle_AllyND_1", "Youmu_Text_Battle_AllyND_1" },
                {"Character/Youmu_Text_Battle_AllyND_2", "Youmu_Text_Battle_AllyND_2" },
                {"Character/Youmu_Text_Battle_Cri_0", "Youmu_Text_Battle_Cri_0" },
                {"Character/Youmu_Text_Battle_Cri_1", "Youmu_Text_Battle_Cri_1" },
                {"Character/Youmu_Text_Battle_Cri_2", "Youmu_Text_Battle_Cri_2" },
                {"Character/Youmu_Text_Battle_Healed_0", "Youmu_Text_Battle_Healed_0" },
                {"Character/Youmu_Text_Battle_Healed_1", "Youmu_Text_Battle_Healed_1" },
                {"Character/Youmu_Text_Battle_Idle_0", "Youmu_Text_Battle_Idle_0" },
                {"Character/Youmu_Text_Battle_Kill_0", "Youmu_Text_Battle_Kill_0" },
                {"Character/Youmu_Text_Battle_ND_0", "Youmu_Text_Battle_ND_0" },
                {"Character/Youmu_Text_Battle_ND_1", "Youmu_Text_Battle_ND_1" },
                {"Character/Youmu_Text_Battle_ND_2", "Youmu_Text_Battle_ND_2" },
                {"Character/Youmu_Text_Battle_ND_3", "Youmu_Text_Battle_ND_3" },
                {"Character/Youmu_Text_Battle_Start_0", "Youmu_Text_Battle_Start_0" },
                {"Character/Youmu_Text_Battle_Start_1", "Youmu_Text_Battle_Start_1" },
                {"Character/Youmu_Text_Battle_Start_2", "Youmu_Text_Battle_Start_2" },
                {"Character/Youmu_Text_Field_GetItem_0", "Youmu_Text_Field_GetItem_0" },
                {"Character/Youmu_Text_Field_Idle_0", "Youmu_Text_Field_Idle_0" },
                {"Character/Youmu_Text_Field_Idle_1", "Youmu_Text_Field_Idle_1" },
                {"Character/Youmu_Text_Field_Potion_P_0", "Youmu_Text_Field_Potion_P_0" },
                {"Character/Youmu_Text_PharosLeader_0", "Youmu_Text_PharosLeader_0" },
                {"Character/Youmu_Text_PharosLeader_1", "Youmu_Text_PharosLeader_1" },
                {"Character/Youmu_Text_PharosLeader_2", "Youmu_Text_PharosLeader_2" }
            };
        }
        //[HarmonyPatch(typeof(MasterAudio))]
        //[HarmonyPatch("PlaySound")]
        //private class PlaySoundPrefix
        //{
        //    private static bool? GetSceneHasMasterAudio()
        //    {
        //        Type typeFromHandle = typeof(MasterAudio);
        //        PropertyInfo property = typeFromHandle.GetProperty("SceneHasMasterAudio", BindingFlags.Static | BindingFlags.NonPublic);
        //        if (property != null)
        //        {
        //            return (bool)property.GetValue(null, null);
        //        }
        //        return null;
        //    }
        //    private static PlaySoundResult CallPlaySoundAtVolume(string sType, float volumePercentage, Vector3 sourcePosition, double? timeToSchedulePlay, float? pitch = null, Transform sourceTrans = null, string variationName = null, bool attachToSource = false, float delaySoundTime = 0f, bool useVector3 = false, bool makePlaySoundResult = false, bool isChaining = false, bool isSingleSubscribedPlay = false, bool triggeredAsChildGroup = false)
        //    {
        //        Type typeFromHandle = typeof(MasterAudio);
        //        MethodInfo method = typeFromHandle.GetMethod("PlaySoundAtVolume", BindingFlags.Static | BindingFlags.NonPublic);
        //        if (method != null)
        //        {
        //            return (PlaySoundResult)method.Invoke(null, new object[14]
        //            {
        //            sType, volumePercentage, sourcePosition, timeToSchedulePlay, pitch, sourceTrans, variationName, attachToSource, delaySoundTime, useVector3,
        //            makePlaySoundResult, isChaining, isSingleSubscribedPlay, triggeredAsChildGroup
        //            });
        //        }
        //        return null;
        //    }
        //    [HarmonyPrefix]
        //    public static bool Prefix(MasterAudio __instance, ref PlaySoundResult __result, string sType, float volumePercentage = 1f, float? pitch = null, float delaySoundTime = 0f, string variationName = null, double? timeToSchedulePlay = null, bool isChaining = false, bool isSingleSubscribedPlay = false)
        //    {
        //        bool? sceneHasMasterAudio = GetSceneHasMasterAudio();
        //        if (!sceneHasMasterAudio.HasValue || !sceneHasMasterAudio.Value)
        //        {
        //            __result = null;
        //        }
        //        try
        //        {
        //            if (MasterAudio.SoundsReady)
        //            {
        //                __result = CallPlaySoundAtVolume(sType, volumePercentage, Vector3.zero, timeToSchedulePlay, pitch, null, variationName, attachToSource: false, delaySoundTime, useVector3: false, makePlaySoundResult: true, isChaining, isSingleSubscribedPlay);
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            Debug.LogError((object)("Error occurred while playing sound: " + ex.Message));
        //            Debug.Log((object)"电脑该换了哥们，播个音频都能出问题");
        //            __result = null;
        //        }
        //        return false;
        //    }
        //}
        //[HarmonyPatch(typeof(PlayData))]
        //public static class Youmu_PlayDataPlugin
        //{
        //    [HarmonyPrefix]
        //    [HarmonyPatch("RemoveOverlapSkill")]
        //    public static void PlayData_Prefix(Character MyChar, ref List<Skill> Except)
        //    {
        //        List<GDESkillData> lists = new List<GDESkillData>();
        //        lists.AddRange(Character.DataToSkill(MyChar.SkillDatas));
        //        //lists.Add(MyChar.BasicSkill);
        //        bool have = false;
        //        if (MyChar.KeyData == "Youmu")
        //        {
        //            for(int i = 0; i < lists.Count; i++)
        //            {
        //                if (lists[i].KeyID == "S_Youmu_0")
        //                {
        //                    have = true;
        //                }
        //            }
        //            if (have)
        //            {
        //                Skill skill = Skill.TempSkill("S_Youmu_0");
        //                List<Skill> list = new List<Skill>();
        //                if (Except != null)
        //                {
        //                    list = Except;
        //                    list.Add(skill);
        //                }
        //                else
        //                {
        //                    list.Add(skill);
        //                }
        //                Except = list;
        //            }
        //        }
        //    }
        //}
        [Description("幽幽子战中即使幽幽子死了，也不会结束战斗，而是播放演出并生成西行妖")]
        [HarmonyPatch(typeof(BattleSystem))]
        public static class Yuyuko_EnemyClearPlugin
        {
            [HarmonyPostfix]
            [HarmonyPatch("EnemyClear", MethodType.Getter)]
            public static void EnemyClear_Postfix(BattleSystem __instance, ref bool __result)
            {
                if (__result && __instance.AllyTeam.LucyAlly.BuffFind("B_Yuyuko_NoEnd", true))
                {
                    __result = false;
                }
            }
        }
        [Description("与荒野大地图的兼容")]
        [HarmonyPatch(typeof(FieldEventSelect), "FieldEventSelectOpen")]
        public static class Youmu_EventPlugin
        {
            [HarmonyPrefix]
            public static void Youmu_FieldEventSelectOpen_patch(FieldEventSelect __instance, ref List<string> EventList)
            {
                //Debug.Log("检测荒野mod是否启用" + ModManager.IsModEnabled("CrimsonFullMap"));
                if (ModManager.IsModEnabled("CrimsonFullMap") && PlayData.TSavedata.StageNum == 3 && StageSystem.instance?.StageData?.Key == GDEItemKeys.Stage_Stage_Crimson &&
                  !ModManager.getModInfo("Youmu").GetSetting<ToggleSetting>("Yuyuko_Boss").Value)
                {
                    bool event_select = false;
                    bool event_appear = false;
                    for (int i = 0; i < PlayData.TSavedata.RandomEvent_ChooseEvents.Count; i++)
                    {
                        if (PlayData.TSavedata.RandomEvent_ChooseEvents[i] == "Event_SaigyouAyakash")
                        {
                            event_select = true;
                        }
                    }
                    foreach (string name in EventList)
                    {
                        if (name == "Event_SaigyouAyakash")
                        {
                            event_appear = true;
                        }
                    }
                    if (PlayData.TSavedata.StageNum == 3 && !event_select && !event_appear && PlayData.SpalcialRule != GDEItemKeys.SpecialRule_SR_Solo)
                    {
                        EventList[0] = "Event_SaigyouAyakash";
                    }
                }
            }
        }
        //[Description("符卡buff解除时刷新符卡状态")]
        //[HarmonyPatch(typeof(Buff), "SelfStackDestroy")]
        //public static class Youmu_SCPlugin
        //{
        //    [HarmonyPostfix]
        //    public static void Youmu_SCBuffPatch(Buff __instance)
        //    {
        //        if (__instance.BuffData.Key == "B_Youmu_P")
        //        {
        //            foreach (IP_SCUpdate ip in EX_ability_Youmu.GetAll_IP_InBattle<IP_SCUpdate>())
        //            {
        //                //Debug.Log("发现接口！");
        //                ip?.SCUpdate(__instance.BChar, __instance);
        //            }
        //        }
        //    }
        //}
        //[HarmonyPatch(typeof(Skill))]
        //private class SkillPlugin
        //{
        //    [HarmonyPatch("DeleteData")]
        //    [HarmonyPrefix]
        //    private static bool DeleteData_Prefix(Skill __instance, bool Useskill)
        //    {
        //        if (Useskill && !__instance.Disposable && !__instance.isExcept && __instance.AllExtendeds.Exists((Skill_Extended a) => a is SkillExtended_Youmu) &
        //            (__instance.AllExtendeds.Find((Skill_Extended a) => a is SkillExtended_Youmu) as SkillExtended_Youmu).NoUsedDeck)
        //        {
        //            for (int i = 0; i < __instance.MyTeam.Skills.Count; i++)
        //            {
        //                if (__instance.MyTeam.Skills[i] == __instance)
        //                {
        //                    __instance.MyTeam.Skills.RemoveAt(i);
        //                    break;
        //                }
        //            }
        //            return false;
        //        }
        //        return true;
        //    }
        //}
    }
}