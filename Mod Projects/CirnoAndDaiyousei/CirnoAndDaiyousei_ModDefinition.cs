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
    public class CirnoAndDaiyousei_ModDefinition : ModDefinition
    {
        public static bool UseSkin(string Char)
        {
            bool flag;
            if (Char == "Cirno")
            {
                flag = CharacterSkinData.SkinCheck(Char, false) && CharacterSkinData.GetEnableSkinData(Char).skinKey == "Cirno_Explorer";
            }
            else if (Char == "Daiyousei")
            {
                flag = CharacterSkinData.SkinCheck(Char, false) && CharacterSkinData.GetEnableSkinData(Char).skinKey == "Daiyousei_Hope";
            }
            else
            {
                flag = false;
            }
            return flag;
        }
        public static ModAssetInfo AssetInfo
        {
            get
            {
                return ModManager.getModInfo("CirnoAndDaiyousei").assetInfo;
            }
        }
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