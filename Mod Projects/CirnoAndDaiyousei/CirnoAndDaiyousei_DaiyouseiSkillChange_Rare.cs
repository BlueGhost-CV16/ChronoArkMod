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
    public class CirnoAndDaiyousei_DaiyouseiSkillChange_Rare : ModDefinition
    {
        [ModDefinition.CustomGDEAttribute("S_Daiyousei_R_3", "Name")]
        public static string Name(string x)
        {
            if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
            {
                return new GDESkillData("S_Daiyousei_Hope_R_3_View").Name;
            }
            else
            {
                return new GDESkillData("S_Daiyousei_R_3_View").Name;
            }
        }
        //[ModDefinition.CustomGDEAttribute("S_Daiyousei_R_3", "Description")]
        //public static string Description(string x)
        //{
        //    if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
        //    {
        //        return new GDESkillData("S_Daiyousei_Hope_R_3_View").Description;
        //    }
        //    else
        //    {
        //        return new GDESkillData("S_Daiyousei_R_3_View").Description;
        //    }
        //}
        //[ModDefinition.CustomGDEAttribute("S_Daiyousei_R_3", "Target")]
        //public static string Target(string x)
        //{
        //    if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
        //    {
        //        return "enemy";
        //    }
        //    else
        //    {
        //        return "ally";
        //    }
        //}
        //[ModDefinition.CustomGDEAttribute("S_Daiyousei_R_3", "IgnoreTaunt")]
        //public static bool IgnoreTaunt(bool x)
        //{
        //    return CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei");
        //}
        //[ModDefinition.CustomGDEAttribute("S_Daiyousei_R_3", "NotCount")]
        //public static bool NotCount(bool x)
        //{
        //    return !CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei");
        //}
        //[ModDefinition.CustomGDEAttribute("S_Daiyousei_R_3", "Disposable")]
        //public static bool Disposable(bool x)
        //{
        //    return !CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei");
        //}
        //[ModDefinition.CustomGDEAttribute("S_Daiyousei_R_3", "Counting")]
        //public static int Counting(int x)
        //{
        //    int result;
        //    if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
        //    {
        //        return 4;
        //    }
        //    else
        //    {
        //        return 0;
        //    }
        //    return result;
        //}
        [ModDefinition.CustomGDEAttribute("S_Daiyousei_R_3", "Image_0")]
        public static string Image_0(string x)
        {
            if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
            {
                return CirnoAndDaiyousei_ModDefinition.AssetInfo.ImageFromFile("S_Daiyousei_Hope_R_3\\S_Daiyousei_Hope_R_3_Image_0.png");
            }
            else
            {
                return CirnoAndDaiyousei_ModDefinition.AssetInfo.ImageFromFile("S_Daiyousei_R_3\\S_Daiyousei_R_3_Image_0.png");
            }
        }
        [ModDefinition.CustomGDEAttribute("S_Daiyousei_R_3", "Image_1")]
        public static string Image_1(string x)
        {
            if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
            {
                return CirnoAndDaiyousei_ModDefinition.AssetInfo.ImageFromFile("S_Daiyousei_Hope_R_3\\S_Daiyousei_Hope_R_3_Image_1.png");
            }
            else
            {
                return CirnoAndDaiyousei_ModDefinition.AssetInfo.ImageFromFile("S_Daiyousei_R_3\\S_Daiyousei_R_3_Image_1.png");
            }
        }
        [ModDefinition.CustomGDEAttribute("S_Daiyousei_R_3", "Image_2")]
        public static string Image_2(string x)
        {
            if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
            {
                return CirnoAndDaiyousei_ModDefinition.AssetInfo.ImageFromFile("S_Daiyousei_Hope_R_3\\S_Daiyousei_Hope_R_3_Image_2.png");
            }
            else
            {
                return CirnoAndDaiyousei_ModDefinition.AssetInfo.ImageFromFile("S_Daiyousei_R_3\\S_Daiyousei_R_3_Image_2.png");
            }
        }
        //[ModDefinition.CustomGDEAttribute("S_Saine_ldhj", "Particle")]
        //public static string Particle(string x)
        //{
        //    if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
        //    {
        //        return "Particle/Ilya/Ilya_5";
        //    }
        //    else
        //    {
        //        return "Particle/flare_lv1";
        //    }
        //}
        //[ModDefinition.CustomGDEAttribute("S_Daiyousei_R_3", "Effect_Target")]
        //public static string Effect_Target(string x)
        //{
        //    if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
        //    {
        //        return "SE_T_S_Daiyousei_Hope_R_3";
        //    }
        //    else
        //    {
        //        return "SE_T_S_Daiyousei_R_3";
        //    }
        //}
        [ModDefinition.CustomGDEAttribute("S_Daiyousei_R_3", "Effect_Self")]
        public static string Effect_Self(string x)
        {
            if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
            {
                return "SE_S_S_Daiyousei_Hope_R_3";
            }
            else
            {
                return "SE_S_S_Daiyousei_R_3";
            }
        }
        [ModDefinition.CustomGDEAttribute("S_Daiyousei_R_3", "SkillExtended")]
        public static List<string> SkillExtended(List<string> x)
        {
            List<string> skillExtended;
            if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
            {
                skillExtended = new GDESkillData("S_Daiyousei_Hope_R_3_View").SkillExtended;
            }
            else
            {
                skillExtended = new GDESkillData("S_Daiyousei_R_3_View").SkillExtended;
            }
            return skillExtended;
        }
        //[ModDefinition.CustomGDEAttribute("S_Daiyousei_R_3", "PlusKeyWords")]
        //public static List<string> PlusKeyWords(List<string> x)
        //{
        //    List<string> result;
        //    if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
        //    {
        //        return new List<string>
        //        {
        //            "KeyWord_Saine_Eight"
        //        };
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}
        [ModDefinition.CustomGDEAttribute("S_Daiyousei_R_3", "PlusSkillView")]
        public static string PlusSkillView(string x)
        {
            if (CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei"))
            {
                return "S_Daiyousei_R_3_View";
            }
            else
            {
                return "S_Daiyousei_Hope_R_3_View";
            }
        }
    }
    //[CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Skill_S_Daiyousei_R_3), nameof(GDESkillData.KeyID))]
    //public static string Daiyousei_Hope_Skill_KeyID(string KeyID)
    //{
    //    if (CirnoAndDaiyousei_Skin_ModDefinition.CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei")("Daiyousei"))
    //    {
    //        return Skill.TempSkill("S_Daiyousei_Hope_R_3").MySkill.KeyID;
    //    }
    //    return KeyID;
    //}
    //[CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Skill_S_Daiyousei_R_3), nameof(GDESkillData.Description))]
    //public static string Daiyousei_Hope_Skill_Description(string passive)
    //{
    //    if (CirnoAndDaiyousei_Skin_ModDefinition.CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei")("Daiyousei"))
    //    {
    //        return Skill.TempSkill("S_Daiyousei_Hope_R_3").MySkill.Description;
    //    }
    //    return passive;
    //}
    //[CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Skill_S_Daiyousei_R_3), nameof(GDESkillData.Particle_Path))]
    //public static string Daiyousei_Hope_Skill_Particle_Path(string passive)
    //{
    //    if (CirnoAndDaiyousei_Skin_ModDefinition.CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei")("Daiyousei"))
    //    {
    //        return Skill.TempSkill("S_Daiyousei_Hope_R_3").MySkill.Particle_Path;
    //    }
    //    return passive;
    //}
    //[CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Skill_S_Daiyousei_R_3), nameof(GDESkillData.Target))]
    //public static GDEs_targettypeData Daiyousei_Hope_Skill_Target(GDEs_targettypeData target)
    //{
    //    if (CirnoAndDaiyousei_Skin_ModDefinition.CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei")("Daiyousei"))
    //    {
    //        return Skill.TempSkill("S_Daiyousei_Hope_R_3").MySkill.Target;
    //    }
    //    return target;
    //}
    //[CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Skill_S_Daiyousei_R_3), nameof(GDESkillData.IgnoreTaunt))]
    //public static bool Daiyousei_Hope_Skill_IgnoreTaunt(bool IgnoreTaunt)
    //{
    //    if (CirnoAndDaiyousei_Skin_ModDefinition.CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei")("Daiyousei"))
    //    {
    //        return Skill.TempSkill("S_Daiyousei_Hope_R_3").MySkill.IgnoreTaunt;
    //    }
    //    return IgnoreTaunt;
    //}
    //[CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Skill_S_Daiyousei_R_3), nameof(GDESkillData.Effect_Target))]
    //public static GDESkillEffectData Daiyousei_Hope_Skill_Effect_Target(GDESkillEffectData Effect_Target)
    //{
    //    if (CirnoAndDaiyousei_Skin_ModDefinition.CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei")("Daiyousei"))
    //    {
    //        return Skill.TempSkill("S_Daiyousei_Hope_R_3").MySkill.Effect_Target;
    //    }
    //    return Effect_Target;
    //}
    //[CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Skill_S_Daiyousei_R_3), nameof(GDESkillData.Effect_Self))]
    //public static GDESkillEffectData Daiyousei_Hope_Skill_Effect_Self(GDESkillEffectData Effect_Self)
    //{
    //    if (CirnoAndDaiyousei_Skin_ModDefinition.CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei")("Daiyousei"))
    //    {
    //        return Skill.TempSkill("S_Daiyousei_Hope_R_3").MySkill.Effect_Self;
    //    }
    //    return Effect_Self;
    //}
    //[CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Skill_S_Daiyousei_R_3), nameof(GDESkillData.Image_0_Path))]
    //public static string Daiyousei_Hope_Skill_Image_0_Path(string passive)
    //{
    //    if (CirnoAndDaiyousei_Skin_ModDefinition.CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei")("Daiyousei"))
    //    {
    //        return Skill.TempSkill("S_Daiyousei_Hope_R_3").MySkill.Image_0_Path;
    //    }
    //    return passive;
    //}
    //[CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Skill_S_Daiyousei_R_3), nameof(GDESkillData.Image_1_Path))]
    //public static string Daiyousei_Hope_Skill_Image_1_Path(string passive)
    //{
    //    if (CirnoAndDaiyousei_Skin_ModDefinition.CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei")("Daiyousei"))
    //    {
    //        return Skill.TempSkill("S_Daiyousei_Hope_R_3").MySkill.Image_0_Path;
    //    }
    //    return passive;
    //}
    //[CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Skill_S_Daiyousei_R_3), nameof(GDESkillData.Image_2_Path))]
    //public static string Daiyousei_Hope_Skill_Image_2_Path(string passive)
    //{
    //    if (CirnoAndDaiyousei_Skin_ModDefinition.CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei")("Daiyousei"))
    //    {
    //        return Skill.TempSkill("S_Daiyousei_Hope_R_3").MySkill.Image_0_Path;
    //    }
    //    return passive;
    //}
    //[CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Skill_S_Daiyousei_R_3), nameof(GDESkillData.SkillExtended))]
    //public static List<String> Daiyousei_Hope_Skill_SkillExtended(List<String> SkillExtended)
    //{
    //    if (CirnoAndDaiyousei_Skin_ModDefinition.CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei")("Daiyousei"))
    //    {
    //        return Skill.TempSkill("S_Daiyousei_Hope_R_3").MySkill.SkillExtended;
    //    }
    //    return SkillExtended;
    //}
    //[CustomGDE(typeof(ModItemKeys), nameof(ModItemKeys.Skill_S_Daiyousei_R_3), nameof(GDESkillData.PlusSkillView))]
    //public static string Daiyousei_Hope_Skill_PlusSkillView(string passive)
    //{
    //    if (CirnoAndDaiyousei_Skin_ModDefinition.CirnoAndDaiyousei_ModDefinition.UseSkin("Daiyousei")("Daiyousei"))
    //    {
    //        return Skill.TempSkill("S_Daiyousei_Hope_R_3").MySkill.PlusSkillView;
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