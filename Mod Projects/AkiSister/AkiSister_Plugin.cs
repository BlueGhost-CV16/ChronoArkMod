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
using ChronoArkMod.ModData.Settings;
using UnityEngine.Profiling.Memory.Experimental;
using System.Windows.Forms;
using Steamworks;
namespace AkiSister
{
    public class AkiSister_Plugin: ChronoArkPlugin
    {
        [PluginConfig("AkiSister_Plugin", "BlueGhost", "1.0.0")]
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
            var skillComparerPrefix = typeof(AkiSister_Plugin).GetMethod("SkillComparerPrefix");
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
            "AkiMinoriko" , "AkiSizuha"
        };
        public static bool SkillComparerPrefix(GameObject x, GameObject y, ref int __result)
        {
            SkillPrefab xSkillPrefab = x?.GetComponent<SkillPrefab>();
            if (!AkiSister_Plugin.CHAR_KEY.Contains(xSkillPrefab.CharKey))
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
        [Description("Buff每解除1层，触发1次时点")]
        [HarmonyPatch(typeof(Buff), "SelfStackDestroy")]
        public static class AkiSister_BuffPlugin
        {
            [HarmonyPostfix]
            public static void AkiSister_SelfStackDestroyPatch(Buff __instance)
            {
                if (__instance.BuffData.Key == "B_AkiSizuha_P_S")
                {
                    foreach (IP_AkiSizuha_Update ip in __instance.BChar.IReturn<IP_AkiSizuha_Update>())
                    {
                        //Debug.Log("发现接口！");
                        ip?.AkiSizuha_Update();
                    }
                }
                if (__instance.BuffData.Key == "B_AkiMinoriko_P_S")
                {
                    foreach (IP_AkiMinoriko_Update ip in __instance.BChar.IReturn<IP_AkiMinoriko_Update>())
                    {
                        //Debug.Log("发现接口！");
                        ip?.AkiMinoriko_Update();
                    }
                }
            }
        }
        [Description("收成的预感的实现")]
        [HarmonyPatch(typeof(BattleTeam))]
        public static class AkiMinoriko_DrawPlugin
        {
            [HarmonyPostfix]
            [HarmonyPatch("_Draw", new Type[] {typeof(int), typeof(BattleTeam.DrawInput) })]
            public static void P_AkiMinoriko_Draw(int Num, BattleTeam.DrawInput input, BattleTeam __instance, ref IEnumerator __result)
            {
                IEnumerator _Draw(IEnumerator origin)
                {
                    bool Draw = false;
                    BattleChar MainChar = null;
                    foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
                    {
                        if (battleChar.BuffFind("B_AkiMinoriko_P_0_S"))
                        {
                            Draw = true;
                            MainChar = battleChar;
                            break;
                        }
                    }
                    if (Draw)
                    {
                        int loop_time = MainChar.BuffReturn("B_AkiMinoriko_P_0_S").StackNum <= Num ? MainChar.BuffReturn("B_AkiMinoriko_P_0_S").StackNum : Num;
                        for (int i = 0; i < loop_time; i++)
                        {
                            Skill item = __instance.Skills_Deck[__instance.Skills_Deck.Count - 1];
                            __instance.Skills_Deck.RemoveAt(__instance.Skills_Deck.Count - 1);
                            __instance.Skills_Deck.Insert(0, item);
                            MainChar?.BuffReturn("B_AkiMinoriko_P_0_S")?.SelfStackDestroy();
                            yield return new WaitForFixedUpdate();
                        }
                    }
                    yield return origin;
                }
                __result = _Draw(__result);
            }
        }
        [Description("烧番薯时的彩蛋")]
        [HarmonyPatch(typeof(UI_Camp))]
        public static class AkiMinoriko_CampPlugin
        {
            [HarmonyPrefix]
            [HarmonyPatch("ItemUse")]
            public static void P_AkiMinoriko_Draw(ItemObject select, UI_Camp __instance)
            {
                if (__instance.Main.MainCampScript.SweetPotato == false && select.Item.itemkey == GDEItemKeys.Item_Equip_SweetPotato)
                {
                    foreach (Character character in PlayData.TSavedata.Party)
                    {
                        if (character.KeyData == "AkiMinoriko")
                        {
                            BattleText.InstFieldText(character.GetAllyWindow, AkiSister_ModDefinition.AkiSister_LangSystemDB("Dia/Potatos"));
                            InventoryManager.Reward(ItemBase.GetItem("AkiMinoriko_Potatoes"));
                            return;
                        }
                    }
                }
            }
        }
        [Description("替换关底BOSS")]
        [HarmonyPatch(typeof(StageSystem))]
        private class AkiSister_BossPlugin
        {
            [HarmonyPostfix]
            [HarmonyPatch("BossEnter")]
            public static void BossChange(ref IEnumerator __result, StageSystem __instance)
            {
                __result = SetBoss(__result);
                IEnumerator SetBoss(IEnumerator origin)
                {
                    if (PlayData.TSavedata.GetCustomValue<Boss_AkiSister_Value>() == null)
                    {
                        PlayData.TSavedata.AddCustomValue(new Boss_AkiSister_Value());
                    }
                    Boss_AkiSister_Value value = PlayData.TSavedata.GetCustomValue<Boss_AkiSister_Value>();
                    if (value.eventselect && value.RemoveBoss)
                    {
                        value.RemoveBoss = false;
                        FieldSystem.instance.BattleStart(new GDEEnemyQueueData("Queue_Aki_Normal"), __instance.StageData.BattleMap.Key, NomalBattle: true);
                    }
                    yield return origin;
                }
            }
        }
        [Description("测试用，必出事件")]
        [HarmonyPatch(typeof(FieldEventSelect))]
        public static class AkiSister_EventPlugin
        {
            [HarmonyPrefix]
            [HarmonyPatch("FieldEventSelectOpen")]
            public static void FieldEvent_AkiSister_patch(FieldEventSelect __instance, ref List<string> EventList)
            {
                bool event_select = false;
                bool event_appear = false;
                for (int i = 0; i < PlayData.TSavedata.RandomEvent_ChooseEvents.Count; i++)
                {
                    if (PlayData.TSavedata.RandomEvent_ChooseEvents[i] == "RE_AkiSister")
                    {
                        event_select = true;
                    }
                }
                foreach (string name in EventList)
                {
                    if (name == "RE_AkiSister")
                    {
                        event_appear = true;
                    }
                }
                if (PlayData.TSavedata.StageNum == 2 && ModManager.getModInfo("AkiSister").GetSetting<ToggleSetting>("AkiSister_Event").Value &&
                  !event_select && !event_appear)
                {
                    EventList.Insert(0, "RE_AkiSister");
                }
            }
        }
        [Description("修改闪避结果")]
        [HarmonyPatch(typeof(BattleChar))]
        private class AkiSister_ChangeDodgePlugin
        {
            // Token: 0x06000256 RID: 598 RVA: 0x0000DC98 File Offset: 0x0000BE98
            [HarmonyPostfix]
            [HarmonyPatch("DodgeCheck")]
            public static void AkiSister_DodgeCheckTime(SkillParticle SP, BattleChar __instance, ref bool __result)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.GetGlobalChar())
                {
                    foreach (IP_Dodge_Aki ip_Dodge_Aki in battleChar.IReturn<IP_Dodge_Aki>(null))
                    {
                        ip_Dodge_Aki?.DodgeAki(SP.UseStatus, __instance, SP, ref __result);
                    }
                }
            }
        }
        [Description("修改治疗结果")]
        [HarmonyPatch(typeof(BattleChar))]
        private class AkiSister_ChangeHealPlugin
        {
            // Token: 0x06000256 RID: 598 RVA: 0x0000DC98 File Offset: 0x0000BE98
            [HarmonyPrefix]
            [HarmonyPatch("Heal", new Type[] { typeof(BattleChar), typeof(float), typeof(bool), typeof(bool), typeof(BattleChar.ChineHeal) })]
            public static void AkiSister_DodgeCheckTime(BattleChar User, float Hel, BattleChar __instance)
            {
                foreach (IP_Heal_Aki ip_Heal_Aki in User.IReturn<IP_Heal_Aki>(null))
                {
                    ip_Heal_Aki?.HealAki(__instance, Hel);
                }
            }
        }
    }
}