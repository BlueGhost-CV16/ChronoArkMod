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
using Object = UnityEngine.Object;
using ChronoArkMod.ModData;
using HarmonyLib;
using Mono.Cecil;
using System.Reflection;
using System.Reflection.Emit;
using TMPro;
using System.Windows.Markup;
using ChronoArkMod.ModData.Settings;
using TileTypes;

namespace CirnoAndDaiyousei
{
    public class CirnoAndDaiyousei_Plugin: ChronoArkPlugin
    {
        [PluginConfig("Daiyousei_Plugin", "BlueGhost", "1.0.0")]
        public override void Dispose()
        {
            harmony?.UnpatchSelf();
        }
        Harmony harmony;
        public override void Initialize()
        {
            harmony = new Harmony(GetGuid());
            harmony.PatchAll();
            var skillComparerOriginal = AccessTools.TypeByName("SkillComparer").GetMethod("Compare");
            var skillComparerPrefix = typeof(CirnoAndDaiyousei_Plugin).GetMethod("SkillComparerPrefix");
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
            "Daiyousei" , "Cirno"
        };
        public static bool SkillComparerPrefix(GameObject x, GameObject y, ref int __result)
        {
            SkillPrefab xSkillPrefab = x?.GetComponent<SkillPrefab>();
            if (!CirnoAndDaiyousei_Plugin.CHAR_KEY.Contains(xSkillPrefab.CharKey))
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
        public static ModLocalizationInfo DaiyouseiInfo = ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo;
        [Description("战斗播放语音，需要在LangSystem中写入和LangData一模一样的对话")]
        [HarmonyPatch(typeof(PrintText))]
        [HarmonyPatch("TextInput")]
        private class Daiyousei_TextInput_Prefix
        {
            // Token: 0x06000107 RID: 263 RVA: 0x00005DE4 File Offset: 0x00003FE4
            [HarmonyPrefix]
            public static void Prefix(PrintText __instance, string inText)
            {
                //Debug.Log("文本框弹出");
                if (ModManager.getModInfo("CirnoAndDaiyousei") != null && PlayData.TSavedata.Party.Find((Character a) => a.KeyData == "Daiyousei") != null)
                {
                    //Debug.Log("发现大酱");
                    //ModLocalizationInfo DaiyouseiInfo = ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo;
                    foreach (string text in Dict_Sound.Keys)
                    {
                        if (inText == DaiyouseiInfo.SystemLocalizationUpdate(text))
                        {
                            //Debug.Log("发现对应语音");
                            Daiyousei_PlaySound(Dict_Sound[text]);
                        }
                    }
                }
                if (ModManager.getModInfo("CirnoAndDaiyousei") != null && PlayData.TSavedata.Party.Find((Character a) => a.KeyData == "Cirno") != null)
                {
                    //Debug.Log("发现琪露诺");
                    //ModLocalizationInfo DaiyouseiInfo = ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo;
                    foreach (string text in Dict_Sound.Keys)
                    {
                        if (inText == DaiyouseiInfo.SystemLocalizationUpdate(text))
                        {
                            //Debug.Log("发现对应语音");
                            Daiyousei_PlaySound(Dict_Sound[text]);
                        }
                    }
                }
                //return true;
            }
            private static void Daiyousei_PlaySound(String text)
            {
                if (!Daiyousei_SoundOn)
                {
                    PlaySoundResult PSR = MasterAudio.PlaySound(text);
                    PSR.ActingVariation.SoundFinished += BGMback;
                    Daiyousei_SoundOn = true;
                    PSR = null;
                }
            }
            private static void BGMback()
            {
                Daiyousei_SoundOn = false;
            }
            private static bool Daiyousei_SoundOn;
            private static readonly Dictionary<string, string> Dict_Sound = new Dictionary<string, string>
            {
                //{"Character/Daiyousei_Text_Battle_AllyND_0", "Daiyousei_Text_Battle_AllyND_0" },
                //{"Character/Daiyousei_Text_Battle_AllyND_1", "Daiyousei_Text_Battle_AllyND_1" },
                //{"Character/Daiyousei_Text_Battle_AllyND_2", "Daiyousei_Text_Battle_AllyND_2" },
                {"Character/Daiyousei_Text_Battle_Cri_0", "Daiyousei_Text_Battle_Cri_0" },
                //{"Character/Daiyousei_Text_Battle_Cri_1", "Daiyousei_Text_Battle_Cri_1" },
                //{"Character/Daiyousei_Text_Battle_Cri_2", "Daiyousei_Text_Battle_Cri_2" },
                //{"Character/Daiyousei_Text_Battle_Healed_0", "Daiyousei_Text_Battle_Healed_0" },
                //{"Character/Daiyousei_Text_Battle_Healed_1", "Daiyousei_Text_Battle_Healed_1" },
                {"Character/Daiyousei_Text_Battle_Idle_0", "Daiyousei_Text_Battle_Idle_0" },
                {"Character/Daiyousei_Text_Battle_Kill_0", "Daiyousei_Text_Battle_Kill_0" },
                {"Character/Daiyousei_Text_Battle_ND_0", "Daiyousei_Text_Battle_ND_0" },
                //{"Character/Daiyousei_Text_Battle_ND_1", "Daiyousei_Text_Battle_ND_1" },
                //{"Character/Daiyousei_Text_Battle_ND_2", "Daiyousei_Text_Battle_ND_2" },
                //{"Character/Daiyousei_Text_Battle_ND_3", "Daiyousei_Text_Battle_ND_3" },
                {"Character/Daiyousei_Text_Battle_Start_0", "Daiyousei_Text_Battle_Start_0" },
                //{"Character/Daiyousei_Text_Battle_Start_1", "Daiyousei_Text_Battle_Start_1" },
                //{"Character/Daiyousei_Text_Battle_Start_2", "Daiyousei_Text_Battle_Start_2" },
                {"Character/Daiyousei_Text_Field_GetItem_0", "Daiyousei_Text_Field_GetItem_0" },
                {"Character/Daiyousei_Text_Field_Idle_0", "Daiyousei_Text_Field_Idle_0" },
                //{"Character/Daiyousei_Text_Field_Idle_1", "Daiyousei_Text_Field_Idle_1" },
                {"Character/Daiyousei_Text_Field_Potion_P_0", "Daiyousei_Text_Field_Potion_P_0" },
                {"Character/Daiyousei_Text_PharosLeader_0", "Daiyousei_Text_PharosLeader_0" },
                {"Character/Daiyousei_Text_PharosLeader_1", "Daiyousei_Text_PharosLeader_1" },
                //{"Character/Daiyousei_Text_PharosLeader_2", "Daiyousei_Text_PharosLeader_2" },
                {"Character/Cirno_Text_Battle_AllyND_0", "Cirno_Text_Battle_AllyND_0" },
                {"Character/Cirno_Text_Battle_Cri_0", "Cirno_Text_Battle_Cri_0" },
                {"Character/Cirno_Text_Battle_Cri_1", "Cirno_Text_Battle_Cri_1" },
                {"Character/Cirno_Text_Battle_Cri_2", "Cirno_Text_Battle_Cri_2" },
                {"Character/Cirno_Text_Battle_Healed_0", "Cirno_Text_Battle_Healed_0" },
                {"Character/Cirno_Text_Battle_Healed_1", "Cirno_Text_Battle_Healed_1" },
                {"Character/Cirno_Text_Battle_Idle_0", "Cirno_Text_Battle_Idle_0" },
                {"Character/Cirno_Text_Battle_Kill_0", "Cirno_Text_Battle_Kill_0" },
                {"Character/Cirno_Text_Battle_Kill_1", "Cirno_Text_Battle_Kill_1" },
                {"Character/Cirno_Text_Battle_ND_0", "Cirno_Text_Battle_ND_0" },
                {"Character/Cirno_Text_Battle_ND_1", "Cirno_Text_Battle_ND_1" },
                {"Character/Cirno_Text_Battle_Start_0", "Cirno_Text_Battle_Start_0" },
                {"Character/Cirno_Text_Battle_Start_1", "Cirno_Text_Battle_Start_1" },
                {"Character/Cirno_Text_Field_Idle_0", "Cirno_Text_Field_Idle_0" },
                {"Character/Cirno_Text_Field_Potion_P_0", "Cirno_Text_Field_Potion_P_0" },
                {"Character/Cirno_Text_PharosLeader_0", "Cirno_Text_PharosLeader_0" },
                {"Character/Cirno_Text_PharosLeader_1", "Cirno_Text_PharosLeader_1" },
                {"Character/Cirno_Text_PharosLeader_2", "Cirno_Text_PharosLeader_2" },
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
        //[Description("更换大酱皮肤的被动")]
        //[HarmonyPatch(typeof(PassiveUnlock), "Init")]
        //public static class Daiyousei_PassiveUnlock
        //{
        //    [HarmonyPrefix]
        //    public static void  PassiveInit(Character info, bool ConfirmOn, PassiveUnlock __instance)
        //    {
        //        if (info.KeyData == ModItemKeys.Character_Daiyousei)
        //        {
        //            if (PlayData.TSavedata.GetCustomValue<DaiyouseiSkinCustomValue>()?.DaiyouseiSkin == true)
        //            {
        //                //Debug.Log("使用大酱的皮肤");
        //                info.PassiveDes = DaiyouseiInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_PassiveDes");
        //                info.PassiveName = DaiyouseiInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_PassiveName");
        //            }
        //        }
        //        else if (info.KeyData == ModItemKeys.Character_Cirno)
        //        {
        //            if (PlayData.TSavedata.GetCustomValue<DaiyouseiSkinCustomValue>()?.CirnoSkin == true)
        //            {
        //                //Debug.Log("使用琪露诺的皮肤");
        //                info.PassiveDes = DaiyouseiInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_PassiveDes");
        //                info.PassiveName = DaiyouseiInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_PassiveName");
        //            }
        //        }
        //    }
        //}
        [Description("更换大酱皮肤的选择文本")]
        [HarmonyPatch(typeof(CharacterSkinUI), "ShowInfo")]
        public static class Daiyousei_CharacterSkinUI
        {
            //[HarmonyPrefix]
            //public static void Prefix(SkinPrefab s, CharacterSkinUI __instance)
            //{
            //    if (s._charData.Key == "Daiyousei" && s._skinData?.Key == "Daiyousei_Hope")
            //    {
            //        s._skinData.VFXChangeSkill.Clear();
            //    }
            //}
            [HarmonyPostfix]
            public static void Daiyousei_Postfix(SkinPrefab s, CharacterSkinUI __instance)
            {
                //Debug.Log("选择皮肤");
                if (s._charData.Key == "Daiyousei" && s._skinData?.Key == "Daiyousei_Hope")
                {
                    //Debug.Log("选择大酱的皮肤");
                    //if (!__instance.TMP_SkinChangeDesc.text.IsEmpty())
                    //{
                    //    __instance.TMP_SkinChangeDesc.text += "\n";
                    //}
                    TextMeshProUGUI tMP_SkinChangeDesc0 = __instance.TMP_SkinChangeDesc;
                    tMP_SkinChangeDesc0.text = tMP_SkinChangeDesc0.text + "-" + DaiyouseiInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_SkinChange1");
                    tMP_SkinChangeDesc0.text = tMP_SkinChangeDesc0.text + "\n" + "-" + DaiyouseiInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_SkinChange2");
                    tMP_SkinChangeDesc0.text = tMP_SkinChangeDesc0.text + "\n" + "-" + DaiyouseiInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_SkinChange3");
                }
                if (s._charData.Key == "Cirno" && s._skinData?.Key == "Cirno_Explorer")
                {
                    //Debug.Log("选择大酱的皮肤");
                    //if (!__instance.TMP_SkinChangeDesc.text.IsEmpty())
                    //{
                    //    __instance.TMP_SkinChangeDesc.text += "\n";
                    //}
                    TextMeshProUGUI tMP_SkinChangeDesc0 = __instance.TMP_SkinChangeDesc;
                    tMP_SkinChangeDesc0.text = tMP_SkinChangeDesc0.text + "-" + DaiyouseiInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_SkinChange1");
                    tMP_SkinChangeDesc0.text = tMP_SkinChangeDesc0.text + "\n" + "-" + DaiyouseiInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_SkinChange2");
                    tMP_SkinChangeDesc0.text = tMP_SkinChangeDesc0.text + "\n" + "-" + DaiyouseiInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_SkinChange3");
                }
            }
        }
        //[Description("更换大酱皮肤的技能")]
        //[HarmonyPatch(typeof(PlayData), "DataBaseInit")]
        //public static class Daiyousei_PlayData
        //{
        //    [HarmonyPostfix]
        //    public static void Daiyousei_Postfix(PlayData __instance)
        //    {
        //        if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
        //        {
        //            //Debug.Log(PlayData._ALLSKILLLIST.Find((GDESkillData a) => a.KeyID == "S_Daiyousei_0"));
        //            PlayData._ALLSKILLLIST.Remove(PlayData._ALLSKILLLIST.Find((GDESkillData a) => a.KeyID == "S_Daiyousei_0"));
        //            PlayData._ALLRARESKILLLIST.Remove(PlayData._ALLRARESKILLLIST.Find((GDESkillData a) => a.KeyID == "S_Daiyousei_R_3"));
        //            //PlayData._ALLSKILLLIST.Add(new GDESkillData("S_Daiyousei_Hope_0_View"));
        //        }
        //        else if (!CharacterSkinData.SkinCheck(ModItemKeys.Character_Daiyousei))
        //        {
        //            PlayData._ALLSKILLLIST.Remove(PlayData._ALLSKILLLIST.Find((GDESkillData a) => a.KeyID == "S_Daiyousei_Hope_0"));
        //            PlayData._ALLRARESKILLLIST.Remove(PlayData._ALLRARESKILLLIST.Find((GDESkillData a) => a.KeyID == "S_Daiyousei_Hope_R_3"));
        //        }
        //        if (CirnoAndDaiyousei_ModDefinition.UseSkin("Cirno"))
        //        {
        //            //Debug.Log(PlayData._ALLSKILLLIST.Find((GDESkillData a) => a.KeyID == "S_Cirno_9"));
        //            PlayData._ALLSKILLLIST.Remove(PlayData._ALLSKILLLIST.Find((GDESkillData a) => a.KeyID == "S_Cirno_9"));
        //            PlayData._ALLRARESKILLLIST.Remove(PlayData._ALLRARESKILLLIST.Find((GDESkillData a) => a.KeyID == "S_Cirno_R_3"));
        //            //PlayData._ALLSKILLLIST.Add(new GDESkillData("S_Cirno_Explorer_1"));
        //        }
        //        else if (!CharacterSkinData.SkinCheck(ModItemKeys.Character_Cirno))
        //        {
        //            PlayData._ALLSKILLLIST.Remove(PlayData._ALLSKILLLIST.Find((GDESkillData a) => a.KeyID == "S_Cirno_Explorer_1"));
        //            PlayData._ALLRARESKILLLIST.Remove(PlayData._ALLRARESKILLLIST.Find((GDESkillData a) => a.KeyID == "S_Cirno_Explorer_R_3"));
        //        }
        //    }
        //}
        [Description("实现⑨的换牌探底")]
        [HarmonyPatch(typeof(SkillButton), "ClickWaste")]
        public static class Daiyousei_SkillButton
        {
            [HarmonyPrefix]
            public static void Daiyousei_Prefix(SkillButton __instance)
            {
                foreach (BattleChar battleChar in __instance.Myskill.Master.MyTeam.Chars)   
                {
                    if (battleChar.BuffFind("B_Cirno_Explorer_R_3") || battleChar.BuffFind("B_Cirno_Explorer_R_3_0"))
                    {
                        BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(CustomMethods.Dredge(battleChar), new SkillButton.SkillClickDel(CustomMethods.Dredge_Del),
                          ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo.SystemLocalizationUpdate("BattleDia/DredgeDes"), true));
                        BattleSystem.DelayInput(new WaitForSecondsRealtime(0.1f));
                        break;
                    }
                }
            }
        }
        //[Description("更换大酱皮肤的角色被动名字")]
        //[HarmonyPatch(typeof(Character), "Set_AllyData")]
        //public static class Daiyousei_PassiveName
        //{
        //    [HarmonyPostfix]
        //    public static void Postfix(GDECharacterData Data, Character __instance)
        //    {
        //        if (__instance?.KeyData == ModItemKeys.Character_Daiyousei)
        //        {
        //            if (CharacterSkinData.GetEnableSkinData(__instance?.KeyData)?.Key == "Daiyousei_Hope")
        //            {
        //                __instance.PassiveName = DaiyouseiInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_PassiveName");
        //            }
        //        }
        //    }
        //}
        //[Description("更换大酱皮肤的角色被动描述")]
        //[HarmonyPatch(typeof(GDECharacterData), "PassiveDes", MethodType.Getter)]
        //public static class Daiyousei_PassiveDes_Prefix
        //{
        //    [HarmonyPostfix]
        //    public static void Postfix(GDECharacterData __instance, ref string __result)
        //    {
        //        if (__instance?.Key == ModItemKeys.Character_Daiyousei)
        //        {
        //            if (CharacterSkinData.GetEnableSkinData(__instance?.Key)?.Key == "Daiyousei_Hope")
        //            {
        //                __result = DaiyouseiInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_PassiveDes");
        //            }
        //        }
        //    }
        //}
        [Description("大妖精解锁前，强制出现事件妖精之家")]
        [HarmonyPatch(typeof(FieldEventSelect))]
        [HarmonyPatch("FieldEventSelectOpen")]
        public static class EventPlugin
        {
            [HarmonyPrefix]
            public static void FieldEvent_Daiyousei_patch(FieldEventSelect __instance, ref List<string> EventList)
            {
                bool event_select = false;
                bool event_appear = false;
                for (int i = 0; i < PlayData.TSavedata.RandomEvent_ChooseEvents.Count; i++)
                {
                    if (PlayData.TSavedata.RandomEvent_ChooseEvents[i] == "RE_DaiyouseiHouse")
                    {
                        event_select = true;
                    }
                }
                foreach (string name in EventList)
                {
                    if (name == "RE_DaiyouseiHouse")
                    {
                        event_appear = true;
                    }
                }
                Debug.Log(PlayData.TSavedata.Party.Find((Character a) => a.KeyData == "Cirno") != null);
                Debug.Log(SaveManager.NowData.unlockList.UnlockCharacter);
                if (PlayData.TSavedata.StageNum == 1 && !event_select && !event_appear && PlayData.TSavedata.Party.Find((Character a) => a.KeyData == "Cirno") != null &&
                  !SaveManager.NowData.unlockList.UnlockCharacter.Contains("Daiyousei") && PlayData.SpalcialRule != GDEItemKeys.SpecialRule_SR_Solo)
                {
                    EventList.Insert(0, "RE_DaiyouseiHouse");
                }
            }
            [HarmonyPrefix]
            public static void FieldEvent_LettyWhiterock_patch(FieldEventSelect __instance, ref List<string> EventList)
            {
                bool event_select = false;
                bool event_appear = false;
                for (int i = 0; i < PlayData.TSavedata.RandomEvent_ChooseEvents.Count; i++)
                {
                    if (PlayData.TSavedata.RandomEvent_ChooseEvents[i] == "RE_LettyWhiterockBattle")
                    {
                        event_select = true;
                    }
                }
                foreach (string name in EventList)
                {
                    if (name == "RE_LettyWhiterockBattle")
                    {
                        event_appear = true;
                    }
                }
                if (PlayData.TSavedata.StageNum == 4 && ModManager.getModInfo("CirnoAndDaiyousei").GetSetting<ToggleSetting>("LettyWhiterock_Event").Value &&
                  !event_select && !event_appear && PlayData.SpalcialRule != GDEItemKeys.SpecialRule_SR_Solo)
                {
                    EventList.Insert(0, "RE_LettyWhiterockBattle");
                }
            }
        }
        [Description("琪露诺和大妖精的皮肤解锁")]
        [HarmonyPatch(typeof(CharacterSkinUI))]
        [HarmonyPatch("LockUISet")]
        public static class LockSkin_Plugin
        {
            [HarmonyPostfix]
            public static void Skin_Lock_Patch(CharacterSkinUI __instance)
            {
                if (__instance._nowSelectSkin != null && __instance._nowSelectSkin._skinData != null)
                {
                    if (__instance._nowSelectSkin._skinData.Key == "Cirno_Explorer" && !SaveManager.IsUnlock("Cirno_Explorer"))
                    {
                        __instance._applyBtnDesc.text = DaiyouseiInfo.SystemLocalizationUpdate("Character/Skin_Unlock");
                        __instance._applyBtn.interactable = false;
                    }
                    if (__instance._nowSelectSkin._skinData.Key == "Daiyousei_Hope" && !SaveManager.IsUnlock("Daiyousei_Hope"))
                    {
                        __instance._applyBtnDesc.text = DaiyouseiInfo.SystemLocalizationUpdate("Character/Skin_Unlock");
                        __instance._applyBtn.interactable = false;
                    }
                }
            }
            //public static List<string> skinList = new List<string>
            //{
            //    "Daiyousei_Hope"
            //};
        }
        //[HarmonyPatch(typeof(ArkCode))]
        //[HarmonyPatch("MoveTutorial")]
        //public static class Unlock_Plugin
        //{
        //    // Token: 0x0600000B RID: 11 RVA: 0x0000285C File Offset: 0x00000A5C
        //    [HarmonyPostfix]
        //    public static void Daiyousei_Unlock_Patch(ArkCode __instance)
        //    {
        //        Statistics_Character charData = SaveManager.NowData.statistics.GetCharData("Daiyousei");
        //        if (!SaveManager.IsUnlock("Cirno_Explorer"))
        //        {
        //            SaveManager.NowData.statistics.GetCharData().
        //        }
        //    }
        //}
    }
}