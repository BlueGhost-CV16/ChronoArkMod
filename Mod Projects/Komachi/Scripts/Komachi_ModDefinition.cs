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
using static CharacterDocument;
namespace Komachi
{
    public class Komachi_ModDefinition : ModDefinition, IP_TargetedAlly
    {
        public override List<object> BattleChar_ModIReturn(Type type, BattleChar battleChar)
        {
            BattleSystem instance = BattleSystem.instance;
            bool flag = false;
            if (instance != null)
            {
                BattleTeam allyTeam = instance.AllyTeam;
                int? num;
                if (allyTeam == null)
                {
                    num = null;
                }
                else
                {
                    List<BattleChar> aliveChars = allyTeam.AliveChars;
                    num = ((aliveChars != null) ? new int?(aliveChars.Count) : null);
                }
                int? num2 = num;
                int num3 = 0;
                flag = (num2.GetValueOrDefault() > num3 & num2 != null);
            }
            List<object> result;
            if (flag && battleChar == BattleSystem.instance.AllyTeam.AliveChars[0])
            {
                result = new List<object>
                {
                    this
                };
            }
            else
            {
                result = base.BattleChar_ModIReturn(type, battleChar);
            }
            return result;
        }
        public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
        {
            foreach (Skill skill_hand in BattleSystem.instance.AllyTeam.Skills)
            {
                if (skill_hand.MySkill.KeyID == "S_Komachi_1" && skill_hand.ExtendedFind<Skill_Extended_Komachi>()?.Distance_Changed == true && BattleSystem.instance.AllyTeam.AP >= skill_hand.AP - skill_hand.Master.Overload)
                {
                    List<Skill> list = new List<Skill>
                    {
                        Skill.TempSkill("S_Komachi_1_0", skill_hand.Master, skill_hand.Master.MyTeam),
                        Skill.TempSkill("S_Komachi_1_1", skill_hand.Master, skill_hand.Master.MyTeam)
                    };
                    foreach (BattleChar SaveTarget in SaveTargets)
                    {
                        if (SaveTarget.Info.Ally)
                        {
                            BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, new SkillButton.SkillClickDel(Del), ScriptLocalization.UI_Battle_Item.BodyGuardNeck_0, false, false, true, false, true));
                            yield return new WaitForSecondsRealtime(0.2f);
                            break;
                        }
                    }
                    break;
                }
                void Del(SkillButton Mybutton)
                {
                    if (Mybutton.Myskill.MySkill.KeyID == "S_Komachi_1_0")
                    {
                        BattleSystem.instance.AllyTeam.AP -= skill_hand.AP - skill_hand.Master.Overload;
                        BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill_hand, Attacker, true, false, false, skill_hand));
                    if (!skill_hand.Disposable && !skill_hand.isExcept)
                    {
                        skill_hand.Delete(false);
                    }
                    else
                    {
                        skill_hand.Except();
                    }
                    }
                }
            }
            //if (base.Distance_Changed)
            //{
            //    
            //}
        }
        public override Type ModItemKeysType => typeof(ModItemKeys);
        /* //Example
        [CustomGDE(nameof(GDEItemKeys.Character_Sizz),nameof(GDECharacterData.name))]
        public string SizzName
        {
            get
            {
                return $"Sizz(New Name of {ModId})";
            }
        }
        [CustomGDE(nameof(GDEItemKeys.Skill_S_Sizz_2), "UseAp")]
        [CustomGDE(nameof(GDEItemKeys.Skill_S_Sizz_1), "UseAp")]
        public static int Sizz1AP(int oldap)
        {
            return oldap + 1;
        }
        [CustomGDE("S_Sizz_1", nameof(GDESkillData.Except))]
        public static bool Sizz1Except = true;
        */
    }
    /* //Example
    public class ExampleSkill : CustomSkillGDE<Komachi_ModDefinition>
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