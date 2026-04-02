using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using DarkTonic.MasterAudio;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using Debug = UnityEngine.Debug;
using ChronoArkMod.ModData;
namespace CirnoAndDaiyousei
{
    public class CirnoAndDaiyousei_Skin_ModDefinition : ModDefinition
    {
        private static readonly ModLocalizationInfo DaiyouseiInfo = ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo;
        [CustomGDE(typeof(ModItemKeys),nameof(ModItemKeys.Character_Cirno),nameof(GDECharacterData.PassiveClassName))]
        public static string Cirno_Explorer_PassiveClassName(string passive = "")
        {
            //Debug.Log("PassiveClassName");
            if (CirnoAndDaiyousei_ModDefinition.UseSkin("Cirno"))
            {
                return typeof(CirnoAndDaiyousei.P_Cirno_Explorer).AssemblyQualifiedName;
                //return "CirnoAndDaiyousei.P_Cirno_Explorer";
            }
            return passive;
        }
        [CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Character_Cirno), nameof(GDECharacterData.PassiveName))]
        public static string Cirno_Explorer_PassiveName(string passive = "")
        {
            //Debug.Log("PassiveIcon_Path");
            if (CirnoAndDaiyousei_ModDefinition.UseSkin("Cirno"))
            {
                return DaiyouseiInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_PassiveName");
            }
            return passive;
        }
        [CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Character_Cirno), nameof(GDECharacterData.PassiveDes))]
        public static string Cirno_Explorer_PassiveDes(string passive = "")
        {
            //Debug.Log("PassiveDes");
            if (CirnoAndDaiyousei_ModDefinition.UseSkin("Cirno"))
            {
                return DaiyouseiInfo.SystemLocalizationUpdate("Character/Cirno_Explorer_PassiveDes");
            }
            return passive;
        }
        //[CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Character_Cirno), nameof(GDECharacterData.PassiveIcon_Path))]
        //public static string Cirno_Explorer_PassiveIcon_Path(string passive = "")
        //{
        //    //Debug.Log("PassiveIcon_Path");
        //    if (UseSkin("Cirno"))
        //    {
        //        return new GDEImageDatasData("Cirno_Explorer_Passive").Sprites_Path[0];
        //        //return ModManager.getModInfo("CirnoAndDaiyousei").assetInfo.ImageFromFile("Cirno_Explorer\\Cirno_ExplorerPassiveIcon.png");
        //        //return "Cirno_Explorer\\Cirno_ExplorerPassiveIcon.png";
        //    }
        //    return passive;
        //}
        [CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Character_Daiyousei), nameof(GDECharacterData.PassiveClassName))]
        public static string Daiyousei_Hope_PassiveClassName(string passive = "")
        {
            //Debug.Log("PassiveClassName");
            if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
            {
                return typeof(CirnoAndDaiyousei.P_Daiyousei_Hope).AssemblyQualifiedName;
                //return "CirnoAndDaiyousei.P_Daiyousei_Hope";
            }
            return passive;
        }
        [CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Character_Daiyousei), nameof(GDECharacterData.PassiveName))]
        public static string Daiyousei_Hope_PassiveName(string passive = "")
        {
            //Debug.Log("PassiveName");
            if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
            {
                return DaiyouseiInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_PassiveName");
            }
            return passive;
        }
        [CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Character_Daiyousei), nameof(GDECharacterData.PassiveDes))]
        public static string Daiyousei_Hope_PassiveDes(string passive = "")
        {
            //Debug.Log("PassiveDes");
            if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
            {
                return DaiyouseiInfo.SystemLocalizationUpdate("Character/Daiyousei_Hope_PassiveDes");
            }
            return passive;
        }
        //[CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Character_Daiyousei), nameof(GDECharacterData.PassiveIcon_Path))]
        //public static string Daiyousei_Hope_PassiveIcon_Path(string passive = "")
        //{
        //    //Debug.Log("PassiveIcon_Path");
        //    if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
        //    {
        //        return new GDEImageDatasData("Daiyousei_Hope_Passive").Sprites_Path[0];
        //        //return ModManager.getModInfo("CirnoAndDaiyousei").assetInfo.ImageFromFile("Daiyousei_Hope\\Daiyousei_HopePassiveIcon.png");
        //        //return "Daiyousei_Hope\\Daiyousei_HopePassiveIcon.png";
        //    }
        //    return passive;
        //}
        //[CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Buff_B_LettyWhiterock_T_0), nameof(GDEBuffData.LifeTime))]
        //public static int LettyWhiterock_T_0_LifeTime(int passive = 2)
        //{
        //    //Debug.Log("PassiveClassName");
        //    if (BattleSystem.instance ==  null)
        //    {
        //        return passive;
        //    }
        //    BattleEnemy LettyWhiterock = BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == "Boss_LettyWhiterock");
        //    if (LettyWhiterock.BuffFind("B_LettyWhiterock_R_S_0"))
        //    {
        //        return 0;
        //        //return "CirnoAndDaiyousei.P_Cirno_Explorer";
        //    }
        //    return passive;
        //}
    }
    /* //Example
    public class ExampleSkill : CustomSkillGDE<CirnoAndDaiyousei_ModDefinition>
    {
        public override string Key()
        {
            return "ExampleSkill"; //it will override your "ExampleSkill" gdata in the mod editor
        }
        public override ModGDEInfo.LoadingType GetLoadingType()
        {
            return ModGDEInfo.LoadingType.Add; 
        }
        public override void SetValue()
        {
            PlusSkillView = ModKey<ExampleSkill>();//for ModDefinition gdata
            User = GDEItemKeys.Character_Azar;//for gdata of orginial game
            SkillExtended = new List<string> { typeof(ExampleSkill_SkillExtended).AssemblyQualifiedName };//for script
            //Image_0 = assetInfo.ImageFromAsset("Your AssetBundle Path", "Path in Unity"); 
        }
        public class ExampleSkill_SkillExtended:Skill_Extended
        {

        }
    }*/
}