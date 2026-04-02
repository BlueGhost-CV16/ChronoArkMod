using ChronoArkMod;
using ChronoArkMod.ModData;
using GameDataEditor;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CirnoAndDaiyousei
{/*
    [HarmonyPatch]
    public static class CirnoAndDaiyousei_SkinPatch
    {
        public static ModLocalizationInfo DaiyouseiInfo = ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo;
        //[HarmonyPatch(typeof(Character))]
        //private class CharSkinPassivePlugins
        //{
        //    [HarmonyPostfix]
        //    [HarmonyPatch("Set_AllyData")]
        //    public static void SetAllyP(Character __instance, GDECharacterData Data)
        //    {
        //        if (__instance.KeyData == "Daiyousei" && CharacterSkinData.SkinCheck("Daiyousei") && CharacterSkinData.GetEnableSkinData("Daiyousei").skinKey == "Daiyousei_Hope")
        //        {
        //            if (ModManager.GetType(typeof(P_Daiyousei_Hope).AssemblyQualifiedName) != null)
        //            {
        //                __instance.PassiveDes = DaiyouseiInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_PassiveDes");
        //                __instance.PassiveName = DaiyouseiInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_PassiveName");
        //                return;
        //            }
        //        }
        //        if (__instance.KeyData == "Cirno" && CharacterSkinData.SkinCheck("Cirno") && CharacterSkinData.GetEnableSkinData("Cirno").skinKey == "Cirno_Explorer")
        //        {
        //            if (ModManager.GetType(typeof(P_Daiyousei_Hope).AssemblyQualifiedName) != null)
        //            {
        //                __instance.PassiveDes = DaiyouseiInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_PassiveDes");
        //                __instance.PassiveName = DaiyouseiInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_PassiveName");
        //                return;
        //            }
        //        }
        //    }
        //}
        [HarmonyPatch(typeof(CharacterWindow))]
        private class CirnoAndDaiyousei_WindowPatch1
        {
            [HarmonyPostfix]
            [HarmonyPatch("Update")]
            public static void CirnoAndDaiyousei_WindowPI(CharacterWindow __instance)
            {
                //Debug.Log("Window!!!");
                if (__instance.AllyCharacter != null && __instance.AllyCharacter.Info.KeyData == "Daiyousei" &&
                   CharacterSkinData.SkinCheck("Daiyousei") && CharacterSkinData.GetEnableSkinData("Daiyousei").skinKey == "Daiyousei_Hope")
                {
                    //__instance.PassiveName.text = DaiyouseiInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_PassiveName");
                    GDEImageDatasData gdeimageDatasData = new GDEImageDatasData("Daiyousei_Hope_Passive");
                    AddressableLoadManager.LoadAsyncAction(gdeimageDatasData.Sprites_Path[0], AddressableLoadManager.ManageType.Character, __instance.PassiveImage);
                    return;
                }
                if (__instance.AllyCharacter != null && __instance.AllyCharacter.Info.KeyData == "Cirno" &&
                   CharacterSkinData.SkinCheck("Cirno") && CharacterSkinData.GetEnableSkinData("Cirno").skinKey == "Cirno_Explorer")
                {
                    //__instance.PassiveName.text = DaiyouseiInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_PassiveName");
                    GDEImageDatasData gdeimageDatasData = new GDEImageDatasData("Cirno_Explorer_Passive");
                    AddressableLoadManager.LoadAsyncAction(gdeimageDatasData.Sprites_Path[0], AddressableLoadManager.ManageType.Character, __instance.PassiveImage);
                    return;
                }
            }
        }
        [HarmonyPatch(typeof(CharacterCollection))]
        private class CirnoAndDaiyousei_CollectionP
        {
            // Token: 0x0600019D RID: 413 RVA: 0x00009C74 File Offset: 0x00007E74
            [HarmonyPostfix]
            [HarmonyPatch("LoadCharStat")]
            public static void CirnoAndDaiyousei_CollectionPP(int n, CharacterCollection __instance)
            {
                if (__instance.CharacterList[n].Key == "Daiyousei" && CharacterSkinData.SkinCheck("Daiyousei") &&
                  CharacterSkinData.GetEnableSkinData("Daiyousei").skinKey == "Daiyousei_Hope")
                {
                    GDEImageDatasData gdeimageDatasData = new GDEImageDatasData("Daiyousei_Hope_Passive");
                    AddressableLoadManager.LoadAsyncAction(gdeimageDatasData.Sprites_Path[0], AddressableLoadManager.ManageType.Collection, __instance.PassiveBtn.image);
                    //__instance.PassiveText.text = DaiyouseiInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_PassiveName");
                    return;
                }
                if (__instance.CharacterList[n].Key == "Cirno" && CharacterSkinData.SkinCheck("Cirno") &&
                  CharacterSkinData.GetEnableSkinData("Cirno").skinKey == "Cirno_Explorer")
                {
                    GDEImageDatasData gdeimageDatasData = new GDEImageDatasData("Cirno_Explorer_Passive");
                    AddressableLoadManager.LoadAsyncAction(gdeimageDatasData.Sprites_Path[0], AddressableLoadManager.ManageType.Collection, __instance.PassiveBtn.image);
                    //__instance.PassiveText.text = DaiyouseiInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_PassiveName");
                    return;
                }
            }
        }
        [HarmonyPatch(typeof(CharSelectMainUIV2))]
        private class CirnoAndDaiyousei_SelectP
        {
            [HarmonyPostfix]
            [HarmonyPatch("ShowInfo")]
            public static void CirnoAndDaiyousei_ShowP(int num, bool Lock, CharSelectMainUIV2 __instance)
            {
                if (__instance.CharDatas[num].Key == "Daiyousei" && CharacterSkinData.SkinCheck("Daiyousei") &&
                  CharacterSkinData.GetEnableSkinData("Daiyousei").skinKey == "Daiyousei_Hope")
                {
                    //__instance.PassiveName.text = DaiyouseiInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_PassiveName");
                    GDEImageDatasData gdeimageDatasData = new GDEImageDatasData("Daiyousei_Hope_Passive");
                    AddressableLoadManager.LoadAsyncAction(gdeimageDatasData.Sprites_Path[0], AddressableLoadManager.ManageType.Stage, __instance.PassiveImage);
                    return;
                }
                if (__instance.CharDatas[num].Key == "Cirno" && CharacterSkinData.SkinCheck("Cirno") &&
                  CharacterSkinData.GetEnableSkinData("Cirno").skinKey == "Cirno_Explorer")
                {
                    //__instance.PassiveName.text = DaiyouseiInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_PassiveName");
                    GDEImageDatasData gdeimageDatasData = new GDEImageDatasData("Cirno_Explorer_Passive");
                    AddressableLoadManager.LoadAsyncAction(gdeimageDatasData.Sprites_Path[0], AddressableLoadManager.ManageType.Stage, __instance.PassiveImage);
                    return;
                }
            }
        }
        [HarmonyPatch(typeof(PassiveUnlock))]
        private class CirnoAndDaiyousei_UnlockP
        {
            [HarmonyPostfix]
            [HarmonyPatch("Init")]
            public static void CirnoAndDaiyousei_unlockp(PassiveUnlock __instance, Character info, bool ConfirmOn = true)
            {
                if (info.KeyData == "Daiyousei" && CharacterSkinData.SkinCheck("Daiyousei") &&
                  CharacterSkinData.GetEnableSkinData("Daiyousei").skinKey == "Daiyousei_Hope")
                {
                    GDEImageDatasData gdeimageDatasData = new GDEImageDatasData("Daiyousei_Hope_Passive");
                    AddressableLoadManager.LoadAsyncAction(gdeimageDatasData.Sprites_Path[0], AddressableLoadManager.ManageType.Character, __instance.PassiveImage);
                    return;
                }
                if (info.KeyData == "Cirno" && CharacterSkinData.SkinCheck("Cirno") &&
                  CharacterSkinData.GetEnableSkinData("Cirno").skinKey == "Cirno_Explorer")
                {
                    GDEImageDatasData gdeimageDatasData = new GDEImageDatasData("Cirno_Explorer_Passive");
                    AddressableLoadManager.LoadAsyncAction(gdeimageDatasData.Sprites_Path[0], AddressableLoadManager.ManageType.Stage, __instance.PassiveImage);
                    return;
                }
            }
        }
        [HarmonyPatch(typeof(CharFace))]
        private class CirnoAndDaiyousei_FaceP
        {
            [HarmonyPostfix]
            [HarmonyPatch("Init")]
            public static void CirnoAndDaiyousei_NewInitP(CharFace __instance)
            {
                if (__instance.AllyCharacter.Info.KeyData == "Daiyousei" && CharacterSkinData.SkinCheck("Daiyousei") &&
                  CharacterSkinData.GetEnableSkinData("Daiyousei").skinKey == "Daiyousei_Hope")
                {
                    //Traverse.Create(__instance).Field("Main").GetValue<CharStatV4>().PassiveNameText.text = DaiyouseiInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_PassiveName");
                    GDEImageDatasData gdeimageDatasData = new GDEImageDatasData("Daiyousei_Hope_Passive");
                    AddressableLoadManager.LoadAsyncAction(gdeimageDatasData.Sprites_Path[0], AddressableLoadManager.ManageType.Character, Traverse.Create(__instance).Field("Main").GetValue<CharStatV4>().PassiveImage);
                    return;
                }
                if (__instance.AllyCharacter.Info.KeyData == "Cirno" && CharacterSkinData.SkinCheck("Cirno") &&
                  CharacterSkinData.GetEnableSkinData("Cirno").skinKey == "Cirno_Explorer")
                {
                    //Traverse.Create(__instance).Field("Main").GetValue<CharStatV4>().PassiveNameText.text = DaiyouseiInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_PassiveName");
                    GDEImageDatasData gdeimageDatasData = new GDEImageDatasData("Cirno_Explorer_Passive");
                    AddressableLoadManager.LoadAsyncAction(gdeimageDatasData.Sprites_Path[0], AddressableLoadManager.ManageType.Character, Traverse.Create(__instance).Field("Main").GetValue<CharStatV4>().PassiveImage);
                    return;
                }
            }
        }
        //[HarmonyPatch(typeof(GDECharacterData))]
        //private class GcharDP
        //{
        //    [HarmonyPostfix]
        //    [HarmonyPatch("PassiveClassName", MethodType.Getter)]
        //    public static void PassiveClassName(ref string __result, GDECharacterData __instance)
        //    {
        //        if (__instance.Key == "Daiyousei" && CharacterSkinData.SkinCheck("Daiyousei") &&
        //          CharacterSkinData.GetEnableSkinData("Daiyousei").skinKey == "Daiyousei_Hope")
        //        {
        //            __result = typeof(P_Daiyousei_Hope).AssemblyQualifiedName;
        //            return;
        //        }
        //        if (__instance.Key == "Cirno" && CharacterSkinData.SkinCheck("Cirno") &&
        //          CharacterSkinData.GetEnableSkinData("Cirno").skinKey == "Cirno_Explorer")
        //        {
        //            __result = typeof(P_Cirno_Explorer).AssemblyQualifiedName;
        //            return;
        //        }
        //    }
        //}
    }*/
}
