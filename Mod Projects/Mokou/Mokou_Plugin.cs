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

namespace Mokou
{
    [PluginConfig("Mokou_Plugin","BlueGhost","1.0.0")]
    public class Mokou_Plugin : ChronoArkPlugin
    {
        public override void Dispose()
        {
            harmony?.UnpatchSelf();
        }
        Harmony harmony;
        public override void Initialize()
        {
            this.harmony = new Harmony(base.GetGuid());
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
        public class MokouDef : ModDefinition
        {
        }

        // Token: 0x02000037 RID: 55
        public class MokouCharacter : CustomCharacterGDE<Mokou_Plugin.MokouDef>
        {
            public override ModGDEInfo.LoadingType GetLoadingType()
            {
                return ModGDEInfo.LoadingType.Add;
            }
            public override string Key()
            {
                return "Mokou";
            }
            public override void SetValue()
            {
                base.Dialogue_NomalGiftTalk = ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Gift_Normal.asset");
                base.Dialogue_GoodGiftTalks = new List<string>
                {
                    ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Gift_Alcohol.asset"),
                    ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Gift_Alcohol.asset"),
                    ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Gift_Alcohol.asset"),
                    ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Gift_Alcohol.asset")
                };
                base.Dialogue_FriendShipLVTalks = new List<string>
                {
                    ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Lv1.asset"),
                    ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Lv2.asset"),
                    ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_Lv3.asset")
                };
            }
        }

        [Description("图鉴技能顺序排序")]
        private static readonly List<string> CHAR_KEY = new List<string>()
        {
            "Mokou"
        };
        public static bool SkillComparerPrefix(GameObject x, GameObject y, ref int __result)
        {
            SkillPrefab xSkillPrefab = x.GetComponent<SkillPrefab>();
            if (!Mokou_Plugin.CHAR_KEY.Contains(xSkillPrefab.CharKey))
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
        [HarmonyPatch(typeof(PrintText))]
        [HarmonyPatch("TextInput")]
        private class Mokou_TextInput_Prefix
        {
            // Token: 0x06000107 RID: 263 RVA: 0x00005DE4 File Offset: 0x00003FE4
            [HarmonyPrefix]
            public static bool Prefix(PrintText __instance, string inText)
            {
                if (ModManager.getModInfo("Mokou") != null && PlayData.TSavedata.Party.Find((Character a) => a.KeyData == "Mokou") != null)
                {
                    if (inText.Contains(ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Character/Mokou_Text_Battle_Start_0")))
                    {
                        MasterAudio.PlaySound("Mokou_Start");
                    }
                    else if (inText.Contains(ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Character/Mokou_Text_Battle_Kill_0")))
                    {
                        MasterAudio.PlaySound("Mokou_Kill");
                    }
                }
                return true;
            }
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
        //[HarmonyPatch(typeof(BattleTeam))]
        //[HarmonyPatch("CheckFullHand")]
        //private class Mokou_CheckFullHand_Prefix
        //{
        //    // Token: 0x06000107 RID: 263 RVA: 0x00005DE4 File Offset: 0x00003FE4
        //    [HarmonyPrefix]
        //    public static void CheckFullHand_Prefix(BattleTeam __instance)
        //    {
        //        int num = 0;
        //        if (ModManager.getModInfo("Mokou") != null)
        //        {
        //            while (__instance.Skills.Count > 10)
        //            {
        //                //Debug.Log(num);
        //                if (num > 9)
        //                {
        //                    //Debug.Log("丢弃第一张牌");
        //                    break;
        //                }
        //                if (Kaguya_Skill.Contains(__instance.Skills[0].MySkill.KeyID))
        //                {
        //                    //Debug.Log("找到难题");
        //                    __instance.Skills[1].MyButton.HandFullWaste();
        //                }
        //                num++;
        //            }
        //        }
        //    }
        //}
        [HarmonyPatch(typeof(SkillButton))]
        [HarmonyPatch("HandFullWaste")]
        private class Mokou_HandFullWaste_Prefix
        {
            [HarmonyPrefix]
            public static bool HandFullWaste_Prefix(SkillButton __instance)
            {
                if (Kaguya_Skill.Contains(__instance.Myskill.MySkill.KeyID) && Kaguya_Skill.Contains(BattleSystem.instance.AllyTeam.Skills[0].MySkill.KeyID))
                {
                    for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count - 1; i++)
                    {
                        if (Kaguya_Skill.Contains(BattleSystem.instance.AllyTeam.Skills[i].MySkill.KeyID) &&
                          !Kaguya_Skill.Contains(BattleSystem.instance.AllyTeam.Skills[i + 1].MySkill.KeyID))
                        {
                            BattleSystem.instance.AllyTeam.Skills[i + 1].MyButton.HandFullWaste();
                            return false;
                        }
                    }
                }
                return true;
            }
        }
        private static List<string> Kaguya_Skill = new List<string>()
        {
            "S_Kaguya_1_S", "S_Kaguya_2_S",
            "S_Kaguya_3_S", "S_Kaguya_4_S",
            "S_Kaguya_5_S"
        };
        [HarmonyPatch(typeof(BattleSystem))]
        public static class Mokou_EnemyClearPlugin
        {
            [HarmonyPrefix]
            [HarmonyPatch("WinCheck")]
            public static bool WinCheck_Prefix(BattleSystem __instance)
            {
                if (__instance.AllyClear)
                {
                    foreach (BattleChar battleChar in __instance.EnemyTeam.AliveChars)
                    {
                        if (battleChar.Info.KeyData == "Kaguya" && battleChar.BuffFind("B_Kaguya_S_6", false))
                        {
                            battleChar.SimpleTextOut(ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/Kaguya/NoEnd"));
                            foreach (BattleChar battleChar1 in __instance.AllyTeam.Chars)
                            {
                                if (battleChar1.IsDead)
                                {
                                    battleChar1.IsDead = false;
                                    battleChar1.Recovery = battleChar1.Info.get_stat.maxhp;
                                    battleChar1.HP = battleChar.Info.get_stat.maxhp;
                                    //battleChar1.Heal(battleChar1, (float)battleChar1.Info.get_stat.maxhp, false, true, null);
                                    battleChar1.BuffAdd("B_Kaguya_S_6_0", battleChar, false, 0, false, -1, false);
                                }
                            }
                            return false;
                        }
                    }
                }
                return true;
            }
        }
        //[HarmonyPatch(typeof(BattleChar))]
        //[HarmonyPatch("Dead")]    
        //public static class Char_DeadPlugin
        //{
        //    [HarmonyPrefix]
        //    public static bool Dead_patch(BattleChar __instance)
        //    {
        //        if (__instance.Info.KeyData == "Mokou" && __instance.Info.Passive != null && (!__instance.BuffFind("B_Mokou_0") ||
        //              (__instance.BuffFind("B_Mokou_0") && __instance?.BuffReturn("B_Mokou_0").StackNum < __instance?.BuffReturn("B_Mokou_0").BuffData.MaxStack)) &&
        //              (__instance as BattleAlly).UI.gameObject.activeSelf)
        //        {
        //            BattleSystem.DelayInputAfter(EX_ability_Mokou._MokouRebirth(__instance));
        //            //BattleSystem.instance.StartCoroutine(EX_ability_Mokou._MokouRebirth(__instance));
        //            //EX_ability_Mokou.MokouRebirth(__instance);
        //            return false;
        //        }
        //        else
        //        {
        //            return true;
        //        }
        //    }
        //}
        //[HarmonyPatch(typeof(BattleAlly))]
        //[HarmonyPatch("Dead")]
        //public static class Ally_DeadPlugin
        //{
        //    [HarmonyPrefix]
        //    public static bool Dead_patch(BattleChar __instance)
        //    {
        //        if (__instance.Info.KeyData == "Mokou" && __instance.Info.Passive != null && (!__instance.BuffFind("B_Mokou_0") ||
        //              (__instance.BuffFind("B_Mokou_0") && __instance?.BuffReturn("B_Mokou_0").StackNum < __instance?.BuffReturn("B_Mokou_0").BuffData.MaxStack)) &&
        //              (__instance as BattleAlly).UI.gameObject.activeSelf)
        //        {
        //            BattleSystem.DelayInputAfter(EX_ability_Mokou._MokouRebirth(__instance));
        //            //BattleSystem.instance.StartCoroutine(EX_ability_Mokou._MokouRebirth(__instance));
        //            //EX_ability_Mokou.MokouRebirth(__instance);
        //            return false;
        //        }
        //        else
        //        {
        //            return true;
        //        }
        //    }
        //}
        //[HarmonyPatch(typeof(BattleAlly))]
        //[HarmonyPatch("ForceDead")]
        //public static class ForceDeadPlugin
        //{
        //    [HarmonyPrefix]
        //    public static bool ForceDead_patch(BattleChar __instance)
        //    {
        //        if (__instance.Info.KeyData == "Mokou" && __instance.Info.Passive != null && (!__instance.BuffFind("B_Mokou_0") ||
        //              (__instance.BuffFind("B_Mokou_0") && __instance?.BuffReturn("B_Mokou_0").StackNum < __instance?.BuffReturn("B_Mokou_0").BuffData.MaxStack)) &&
        //              (__instance as BattleAlly).UI.gameObject.activeSelf)
        //        {
        //            BattleSystem.DelayInputAfter(EX_ability_Mokou._MokouRebirth(__instance));
        //            //BattleSystem.instance.StartCoroutine(EX_ability_Mokou._MokouRebirth(__instance));
        //            //EX_ability_Mokou.MokouRebirth(__instance);
        //            return false;
        //        }
        //        else
        //        {
        //            return true;
        //        }
        //    }
        //}
    }
    [HarmonyPatch(typeof(FieldEventSelect))]
    [HarmonyPatch("FieldEventSelectOpen")]
    public static class EventPlugin
    {
        [HarmonyPrefix]
        public static void FieldEventSelectOpen_patch(FieldEventSelect __instance , ref List<string> EventList)
        {
            bool event_select = false;
            bool event_appear = false;
            for (int i = 0; i < PlayData.TSavedata.RandomEvent_ChooseEvents.Count; i++)
            {
                if (PlayData.TSavedata.RandomEvent_ChooseEvents[i] == "Bamboo_Forest")
                {
                    event_select = true;
                }
            }
            foreach (string name in EventList)
            {
                if (name == "Bamboo_Forest")
                {
                    event_appear = true;
                }
            }
            if (PlayData.TSavedata.StageNum == 4 && ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Kaguya_Event").Value &&
              !event_select && !event_appear && PlayData.SpalcialRule != GDEItemKeys.SpecialRule_SR_Solo)
            {
                EventList.Insert(0, "Bamboo_Forest");
            }
        }
    }
}
