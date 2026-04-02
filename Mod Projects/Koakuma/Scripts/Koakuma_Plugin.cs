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
using System.Reflection;
using DG.Tweening;
using System.Reflection.Emit;
using Spine;
using System.Windows.Forms;
using System.Windows.Markup;
using ChronoArkMod.ModData.Settings;
namespace Koakuma
{
    public class Koakuma_Plugin : ChronoArkPlugin
    {
        [PluginConfig("Koakuma_Plugin", "BlueGhost", "1.0.0")]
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
            var skillComparerPrefix = typeof(Koakuma_Plugin).GetMethod("SkillComparerPrefix");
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
            "Koakuma", "Koakuma_Knight"
        };
        public static bool SkillComparerPrefix(GameObject x, GameObject y, ref int __result)
        {
            SkillPrefab xSkillPrefab = x?.GetComponent<SkillPrefab>();
            if (!Koakuma_Plugin.CHAR_KEY.Contains(xSkillPrefab.CharKey))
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
        [Description("让「紫水晶的怪异传说」可以指向死亡的友方")]
        public static List<string> SpecialTarget_SkillList = new List<string> { "S_Koakuma_P_3_1" };
        [HarmonyPatch(typeof(BattleSystem))]
        public static class Koakuma_BattleSystemPlugin
        {
            [HarmonyPostfix]
            [HarmonyPatch("IsSelect")]
            public static void Koakuma_IsSelectPatch(BattleSystem __instance, ref bool __result, BattleChar Target, Skill skill)
            {
                if (SpecialTarget_SkillList.Contains(skill.MySkill.KeyID) && Target != skill.Master && Target.Info.Incapacitated)
                {
                    __result = true;
                }
            }

            [HarmonyPostfix]
            [HarmonyPatch("SkillTargetReturn", new Type[] { typeof(Skill), typeof(BattleChar), typeof(BattleChar)})]
            public static void Koakuma_SkillTargetReturnPatch(BattleSystem __instance, ref List<BattleChar> __result, Skill sk, BattleChar Target)
            {
                if (SpecialTarget_SkillList.Contains(sk.MySkill.KeyID) && Target.IsDead)
                {
                    __result.Add(Target);
                }
            }
        }
        [Description("额外回合的实现")]
        [HarmonyPatch(typeof(BattleSystem))]
        public static class Koakuma_MyTurnPlugin
        {
            [HarmonyPrefix]
            [HarmonyPatch("MyTurn")]
            public static bool Koakuma_MyTurnPrefix(ref IEnumerator __result, BattleSystem __instance)
            {
                foreach (BattleAlly ally in __instance.AllyList)
                {
                    if (ally.BuffFind("B_Koakuma_P_7_1"))
                    {
                        ally.BuffReturn("B_Koakuma_P_7_1").SelfStackDestroy();
                        __result = Koakuma_ExtraTurn(__instance);
                        return false;
                    }
                }
                return true;
            }
            private static IEnumerator Koakuma_ExtraTurn(BattleSystem __instance)
            {
                yield return new WaitForSeconds(0.25f);
                if (__instance.BattleEndBool)
                {
                    while (true)
                    {
                        yield return null;
                    }
                }
                __instance.AllyTeam.HandTurnCheck();
                while (__instance.ListWait || __instance.DelayWait)
                {
                    yield return new WaitForSeconds(0.1f);
                }
                __instance.AllyTeam.MyTurn();
                while (__instance.ListWait || __instance.DelayWait)
                {
                    yield return new WaitForSeconds(0.1f);
                }
                yield return new WaitForSeconds(0.15f);
                __instance.EffectDelays.Enqueue(__instance.TurnUpdate());
                while (__instance.ListWait || __instance.DelayWait)
                {
                    yield return new WaitForSeconds(0.1f);
                }
                (Camera.main).GetComponent<SmoothMove>().Rotate(__instance.CamInit);
                __instance.AllyTeam.OneUpdate();
                __instance.AllyTeam.NewTurn();
                __instance.TurnSpacialCharacterParticleUseList.Clear();
                while (__instance.ListWait || __instance.DelayWait)
                {
                    yield return new WaitForSeconds(0.1f);
                }
                __instance.ActWindow.Draw(__instance.AllyTeam, itsdraw: true);
                while (__instance.ListWait || __instance.DelayWait)
                {
                    yield return new WaitForSeconds(0.1f);
                }
                foreach (IP_PlayerTurn item in __instance.IReturn<IP_PlayerTurn>())
                {
                    item?.Turn();
                }
                while (__instance.ListWait || __instance.DelayWait)
                {
                    yield return new WaitForSeconds(0.1f);
                }
                foreach (IP_PlayerTurn_1 item2 in __instance.IReturn<IP_PlayerTurn_1>())
                {
                    item2?.Turn1();
                }
                yield return new WaitForSeconds(0.1f);
            }
        }
        [Description("更改buff层数处的字体")]
        [HarmonyPatch(typeof(BuffObject))]
        public class Koakuma_BuffObjectPlugin
        {
            [HarmonyPatch("Update")]
            [HarmonyPostfix]
            public static void Koakuma_UpdatePatch(BuffObject __instance)
            {
                if (__instance.MyBuff != null && __instance.MyBuff is IP_BuffObject_Updata_Koakuma iP_BuffObject_Updata_Koakuma)
                {
                    iP_BuffObject_Updata_Koakuma.BuffObject_Updata(__instance);
                }
            }
        }
        [Description("修改闪避结果")]
        [HarmonyPatch(typeof(BattleChar))]
        private class Koakuma_ChangeDodgePlugin
        {
            // Token: 0x06000256 RID: 598 RVA: 0x0000DC98 File Offset: 0x0000BE98
            [HarmonyPostfix]
            [HarmonyPatch("DodgeCheck")]
            public static void Koakuma_DodgeCheckTime(SkillParticle SP, BattleChar __instance, ref bool __result)
            {
                foreach (BattleChar battleChar in BattleSystem.instance.GetGlobalChar())
                {
                    foreach (IP_Dodge_Koakuma ip_Dodge_Koakuma in battleChar.IReturn<IP_Dodge_Koakuma>(null))
                    {
                        ip_Dodge_Koakuma?.DodgeKoakuma(SP.UseStatus, __instance, SP, ref __result);
                    }
                }
            }
        }
        //[HarmonyPatch(typeof(MasterMap_Dialogue))]
        //
        //private class Koakuma_BattleChange_Plugin
        //{
        //    [HarmonyPatch("OnlyBattle")]
        //    [HarmonyPrefix]
        //    public static void Koakuma_OnlyBattlePatch(MasterMap_Dialogue __instance)
        //    {
        //        (__instance as MonoBehaviour).
        //    }
        //}
        [Description("进入小恶魔战斗")]
        [HarmonyPatch(typeof(FieldSystem))]
        private class Koakuma_BattleChange_Plugin
        {
            [HarmonyPatch("BattleStart")]
            [HarmonyPrefix]
            public static void Koakuma_BattleStartPatch(FieldSystem __instance, ref GDEEnemyQueueData QueueData, ref string MapKey)
            {
                CV_Koakuma_Boss fairyGameData = CustomMethods.GetFairyGameData();
                if (fairyGameData.replace/* && QueueData.Key == GDEItemKeys.EnemyQueue_LBossFirst_Queue*/)
                {
                    fairyGameData.replace = false;
                    QueueData = new GDEEnemyQueueData("Koakuma_Queue");
                    MapKey = "BattleMap_Koakuma";
                }
            }
            //[HarmonyPostfix]
            //[HarmonyPatch("StageStart")]
            //private static void StageStartPostfix()
            //{
            //    if (ModManager.getModInfo("Koakuma").GetSetting<InputFieldSetting>("Koakuma_Knight_Unlock").Value == "BlueGhost" && !SaveManager.NowData.unlockList.UnlockCharacter.Contains("Koakuma_Knight"))
            //    {
            //        UnlockWindow.Unlock("Unlock_Koakuma_Knight", SaveManager.NowData.unlockList.UnlockCharacter, "Koakuma_Knight", true, true);
            //        //if ()
            //        //{
            //        //SaveManager.NowData.unlockList.UnlockCharacter.Add("Koakuma_Knight");
            //        //}
            //        //else
            //        //{
            //        //    GDECharacterData gdecharacterData = new GDECharacterData("Koakuma_Knight");
            //        //    gdecharacterData.Off = true;
            //        //}
            //    }
            //}
        }
        [Description("游戏结束时记录七曜精粹")]
        [HarmonyPatch(typeof(DataCollectMgr))]
        public static class Koakuma_GameEnd_Plugin
        {
            [HarmonyPatch("GameEnd")]
            [HarmonyPrefix]
            public static void GameEnd_patch(bool Win)
            {
                if (PlayData.TSavedata.StageNum == 0 && !PlayData.TSavedata.GameStarted && !PlayData.TSavedata.IsLoaded)
                {
                    return;
                }
                KoakumaSave_DataCtrl.Save();
            }
        }
        [Description("快速重开时记录七曜精粹")]
        [HarmonyPatch(typeof(SaveManager))]
        public static class ProgressOneSave_Plugin
        {
            [HarmonyPatch("ProgressOneSave")]
            [HarmonyPrefix]
            public static void ProgressOneSave_patch(SaveManager __instance)
            {
                if (PlayData.TSavedata.StageNum == 0 && !PlayData.TSavedata.GameStarted && !PlayData.TSavedata.IsLoaded)
                {
                    return;
                }
                KoakumaSave_DataCtrl.Save();
            }
        }
        [Description("游戏开始时获得七曜精粹")]
        [HarmonyPatch(typeof(FieldSystem))]
        public static class Koakuma_StageStartPlugin
        {
            [HarmonyPatch("StageStart")]
            [HarmonyPrefix]
            public static void StageStart_patch(FieldSystem __instance, string StageKey, out List<string> __state)
            {
                __state = new List<string>();
                if (!PlayData.TSavedata.GameStarted && !PlayData.TSavedata.IsLoaded)
                {
                    CV_Koakuma_Boss fairyGameData = CustomMethods.GetFairyGameData();
                    if (!fairyGameData.keepItemAdded)
                    {
                        fairyGameData.keepItemAdded = true;
                        KoakumaSave koakumaSave = KoakumaSave_DataCtrl.LoadMyData();
                        __state.AddRange(koakumaSave.NextRun_ItemKeys);
                        KoakumaSave_DataCtrl.SaveMyData(koakumaSave);
                    }
                }
            }
            [HarmonyPatch("StageStart")]
            [HarmonyPostfix]
            public static void StageStart_After_patch(FieldSystem __instance, string StageKey, List<string> __state)
            {
                //Debug.Log("GiveItemNum:" + __state.Count);
                if (__state.Count > 0)
                {
                    foreach (string key in __state)
                    {
                        try
                        {
                            //Debug.Log("GiveItem:" + key);
                            PartyInventory.InvenM.AddNewItem(ItemBase.GetItem(key));
                        }
                        catch
                        {
                        }
                    }
                }
            }
        }
        [Description("扎男商店中添加小恶魔挑战")]
        [HarmonyPriority(-1)]
        [HarmonyPatch(typeof(SpecialStore))]
        public static class SpecialStore_Start_Plugin
        {
            [HarmonyPatch("Start")]
            [HarmonyPrefix]
            public static void Start_PrePatch(SpecialStore __instance, out bool __state)
            {
                __state = false;
                if (PlayData.TSavedata.NowStageMapKey == "MasterMap")
                {
                    SpecialStoreSave data_MasterMapStore = PlayData.TSavedata.Data_MasterMapStore;
                    data_MasterMapStore.Load();
                    if (data_MasterMapStore.Data_StoreItems.Count <= 0)
                    {
                        __state = true;
                    }
                }
            }
            [HarmonyPatch("Start")]
            [HarmonyPostfix]
            public static void Start_PostPatch(SpecialStore __instance, bool __state)
            {
                if (__state)
                {
                    __instance.StoreItems.Add(ItemBase.GetItem("Item_Koakuma_Book"));
                    __instance.Save.Save();
                    PlayData.TSavedata.Data_MasterMapStore = __instance.Save;
                }
            }
        }
        [Description("技能图鉴去除召唤物")]
        [HarmonyPatch(typeof(SKillCollection))]
        public class SKillCollection_Plugin
        {
            [HarmonyPatch("Init")]
            [HarmonyTranspiler]
            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                MethodInfo methodInfo = AccessTools.Method(typeof(SKillCollection_Plugin), "RemoveAgentDoll", new Type[1] { typeof(List<string>) });
                List<CodeInstruction> codes = instructions.ToList();
                for (int i = 0; i < codes.Count; i++)
                {
                    if (i >= 4)
                    {
                        bool fm4 = codes[i - 4].opcode == OpCodes.Ldsfld;
                        bool fm3 = codes[i - 3].opcode == OpCodes.Ldarg_0;
                        bool fm2 = codes[i - 2].opcode == OpCodes.Ldflda;
                        bool fm1 = codes[i - 1].opcode == OpCodes.Call;
                        bool fm0 = codes[i].opcode == OpCodes.Pop;
                        bool fm4_2 = false;
                        if (codes[i - 4].operand is FieldInfo && ((FieldInfo)codes[i - 4].operand).Name.Contains("Character"))
                        {
                            fm4_2 = true;
                        }
                        bool fm1_2 = false;
                        if (codes[i - 1].operand is MethodInfo && ((MethodInfo)codes[i - 1].operand).Name.Contains("GetAllDataKeysBySchema"))
                        {
                            fm1_2 = true;
                        }
                        if (fm4 && fm4_2 && fm3 && fm2 && fm1 && fm1_2 && fm0)
                        {
                            yield return codes[i];
                            yield return new CodeInstruction(OpCodes.Ldarg_0);
                            yield return new CodeInstruction(OpCodes.Ldfld, AccessTools.Field(typeof(SKillCollection), "CharKeys"));
                            yield return new CodeInstruction(OpCodes.Call, methodInfo);
                            yield return new CodeInstruction(OpCodes.Pop);
                        }
                        else
                        {
                            yield return codes[i];
                        }
                    }
                    else
                    {
                        yield return codes[i];
                    }
                }
            }
            public static bool RemoveAgentDoll(List<string> charkeys)
            {
                for (int i = 0; i < charkeys.Count; i++)
                {
                    if (ModID(charkeys[i]) == "Koakuma" && !CharKeys.Contains(charkeys[i]) || 
                        (charkeys[i] == "Koakuma_Knight" && !SaveManager.savemanager._NowData.unlockList.UnlockCharacter.Contains(charkeys[i])))
                    {
                        charkeys.RemoveAt(i);
                        i--;
                    }
                }
                return true;
            }
            public static string ModID(string key)
            {
                if (ToolTipWindow.ModInfoCheck(key))
                {
                    foreach (string loadedMod in ModManager.LoadedMods)
                    {
                        if (ModManager.getModInfo(loadedMod).gdeinfo.Added.Contains(key))
                        {
                            return ModManager.getModInfo(loadedMod).id;
                        }
                    }
                }
                return string.Empty;
            }
            static List<string> CharKeys = new List<string>()
            {
                "Koakuma",
                "Koakuma_Knight"
            };
        }
        [Description("特殊的几个技能")]
        public static readonly List<string> CheckSkills = new List<string>
        {
            "S_Koakuma_Knight_P_FakeMagic",
            "S_Koakuma_Knight_P_MagicCard",
            "S_Koakuma_Knight_P_MagicDevice",
            "S_Koakuma_Knight_P_Music",
            "S_Koakuma_Knight_P_Sword"
        };
        [Description("特殊的学习技能机制")]
        [HarmonyPatch(typeof(PlayData))]
        public static class RemoveOverlapSkillPlugin
        {
            [HarmonyPatch("RemoveOverlapSkill")]
            [HarmonyPostfix]
            public static void RemoveOverlapSkill_Patch(PlayData __instance, List<GDESkillData> __result, Character MyChar, List<GDESkillData> SkillList, List<Skill> Except)
            {
                if (MyChar.KeyData == "Koakuma_Knight")
                {
                    //List<GDESkillData> list = new List<GDESkillData>
                    //{
                    //    new GDESkillData("S_Koakuma_Knight_P_FakeMagic"),
                    //    new GDESkillData("S_Koakuma_Knight_P_MagicCard"),
                    //    new GDESkillData("S_Koakuma_Knight_P_MagicDevice"),
                    //    new GDESkillData("S_Koakuma_Knight_P_Music"),
                    //    new GDESkillData("S_Koakuma_Knight_P_Sword")
                    //};
                    Debug.Log("Now Skill Num:" + SkillList.Count);
                    //SkillList.Clear();
                    //SkillList.AddRange(list);
                    //foreach (string keyid in CheckSkills)
                    //{
                    //    SkillList.Add(Skill.TempSkill(keyid, MyChar.GetBattleChar, PlayData.TempBattleTeam).CloneSkill(false, MyChar.GetBattleChar, null, true).MySkill);
                    //    //SkillList.Add(Skill.TempSkill(keyid).MySkill);
                    //}
                    foreach (string skill in CheckSkills)
                    {
                        int num = RandomSave.Instance.getRandomClass(skill).RandomInt(1, 6);
                        __result.RemoveAll((GDESkillData a) => (a.KeyID.Contains(skill) && a.KeyID != skill + "_" + num));
                    }
                    //foreach (GDESkillData gDESkillData in PlayData.ALLSKILLLIST)
                    //{
                    //    if (CheckSkills.Contains(gDESkillData.KeyID) && !__result.Contains(gDESkillData))
                    //    {
                    //        __result.Add(gDESkillData);
                    //    }
                    //}
                    //Debug.Log("Change Skill Num:" + SkillList.Count);
                    //foreach (GDESkillData gDESkillData in SkillList)
                    //{
                    //    Debug.Log("Skill Name:" + gDESkillData.Name);
                    //    Debug.Log("Skill Keyid:" + gDESkillData.KeyID);
                    //}
                }
            }
            //[HarmonyPatch("RemoveOverlapSkill")]
            //[HarmonyPostfix]
            //public static void RemoveOverlapSkill_PostfixPatch(PlayData __instance, Character MyChar, List<GDESkillData> SkillList, List<Skill> Except)
            //{
            //    if (MyChar.KeyData == "Koakuma_Knight")
            //    {
            //        Debug.Log("Last Change Skill Num:" + SkillList.Count);
            //    }
            //}
        }
        [Description("解锁小恶魔剑士")]
        [HarmonyPatch(typeof(ArkCode))]
        public class ArkCodePatch
        {
            // Token: 0x06000006 RID: 6 RVA: 0x000020C4 File Offset: 0x000002C4
            [HarmonyPatch("LucyRoomStart")]
            [HarmonyPostfix]
            public static void LucyRoomPatch(ArkCode __instance)
            {
                if (ModManager.getModInfo("Koakuma").GetSetting<InputFieldSetting>("Koakuma_Knight_Unlock").Value == "BlueGhost" && !SaveManager.NowData.unlockList.UnlockCharacter.Contains("Koakuma_Knight"))
                {
                    UnlockWindow.Unlock("Unlock_Koakuma_Knight", SaveManager.NowData.unlockList.UnlockCharacter, "Koakuma_Knight", true, true);
                }
            }
        }
        [Description("小恶魔剑士解锁前不再显示")]
        [HarmonyPatch(typeof(GDEDataManager))]
        public static class GetAllDataKeysBySchema_Plugin
        {
            [HarmonyPatch("GetAllDataKeysBySchema")]
            [HarmonyPostfix]
            public static void GetAllDataKeysBySchema_patch(string schema, List<string> dataKeys)
            {
                if (ModManager.getModInfo("Koakuma").GetSetting<InputFieldSetting>("Koakuma_Knight_Unlock").Value != "BlueGhost" && !SaveManager.NowData.unlockList.UnlockCharacter.Contains("Koakuma_Knight"))
                {
                    dataKeys.Remove("Koakuma_Knight");
                }
            }
        }
        //[Description("特殊的学习技能机制")]
        //[HarmonyPatch(typeof(Character))]
        //public static class CharacterPlugin
        //{
        //    [HarmonyPatch("UseSoulStone")]
        //    [HarmonyPrefix]
        //    public static bool UseSoulStone_Patch(Character __instance, Skill Data)
        //    {
        //        if (CheckSkills.Contains(Data.MySkill.KeyID))
        //        {
        //            List<GDESkillData> list = new List<GDESkillData>();
        //            List<GDESkillData> mySkills = PlayData.GetMySkills(__instance.KeyData, false);
        //            foreach (GDESkillData gDESkillData in mySkills)
        //            {
        //                if (gDESkillData.KeyID.Contains(Data.MySkill.KeyID))
        //                {
        //                    list.Add(gDESkillData);
        //                }
        //            }
        //            //for (int i = 1; i <= 5; i++)
        //            //{
        //            //    list.Add(Skill.TempSkill(Data.MySkill.KeyID + "_" + i, __instance.GetBattleChar, PlayData.TempBattleTeam).CloneSkill(false, __instance.GetBattleChar, null, true).MySkill);
        //            //};
        //            List<Skill> list1 = RemoveOverlapSkill_Koakuma(__instance, list);
        //            //foreach (Skill_Extended skill_Extended in Data.AllExtendeds)
        //            //{
        //            //    if (PlayData.GetEnforce(false, Data).Contains(skill_Extended))
        //            //    {
        //            //        foreach (Skill skill in list1)
        //            //        {
        //            //            skill.ExtendedAdd_Battle(skill_Extended);
        //            //        }
        //            //    }
        //            //}
        //            foreach (Skill skill2 in list1)
        //            {
        //                if (!SaveManager.IsUnlock(skill2.MySkill.KeyID, SaveManager.NowData.unlockList.SkillPreView))
        //                {
        //                    SaveManager.NowData.unlockList.SkillPreView.Add(skill2.MySkill.KeyID);
        //                }
        //            }
        //            List<Skill> AllSkills = new List<Skill>();
        //            var RandomList = list1.OrderBy(x => RandomSave.Instance.getRandomClass(Data.MySkill.KeyID).RandomInt(list1.Count)).Take(3);
        //            AllSkills.AddRange(RandomList);
        //            FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(AllSkills, SkillAdd, ScriptLocalization.System_Item.SkillAdd, ShowMySkillBtn: true));
        //            return false;
        //        }
        //        return true;
        //    }
        //    static void SkillAdd(SkillButton Mybutton)
        //    {
        //        Mybutton.Myskill.Master.Info.UseSoulStone(Mybutton.Myskill);
        //        UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
        //    }
        //    static List<Skill> RemoveOverlapSkill_Koakuma(Character MyChar, List<GDESkillData> SkillList)
        //    {
        //        List<GDESkillData> list = new List<GDESkillData>();
        //        list.AddRange(Character.DataToSkill(MyChar.SkillDatas));
        //        list.Add(MyChar.BasicSkill.SkillInfo);
        //        int num = 2;
        //        if (PlayData.TSavedata.SpRule != null)
        //        {
        //            num = PlayData.TSavedata.SpRule.RuleChange.OverlapSkillLimit;
        //        }
        //        if (PlayData.TSavedata.bMist != null)
        //        {
        //            num = PlayData.TSavedata.bMist.RuleChange.OverlapSkillLimit;
        //        }
        //        for (int i = 0; i < SkillList.Count; i++)
        //        {
        //            int num2 = 0;
        //            if (num2 < num)
        //            {
        //                foreach (GDESkillData gdeskillData in list)
        //                {
        //                    if (gdeskillData != null && SkillList[i] != null && (SkillList[i].KeyID == gdeskillData.KeyID || SkillList[i].KeyID == gdeskillData.Key))
        //                    {
        //                        if (SkillList[i].Rare)
        //                        {
        //                            num2 = num;
        //                        }
        //                        else
        //                        {
        //                            num2++;
        //                            if (num2 >= num)
        //                            {
        //                                break;
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //            if (num != 0 && num2 >= num)
        //            {
        //                SkillList.Remove(SkillList[i]);
        //                i--;
        //            }
        //        }
        //        List<Skill> list1 = new List<Skill>();
        //        foreach (GDESkillData skillData in list)
        //        {
        //            list1.Add(Skill.TempSkill(skillData.KeyID, MyChar.GetBattleChar, PlayData.TempBattleTeam));
        //        }
        //        return list1;
        //    }
        //}
        //[Description("演出中取消黑雾")]
        //[HarmonyPatch]
        //public static class FogTurnPatch
        //{
        //    // Token: 0x06000071 RID: 113 RVA: 0x000061B4 File Offset: 0x000043B4
        //    [HarmonyPatch(typeof(BattleSystem), "Update")]
        //    [HarmonyPostfix]
        //    public static void Postfix(BattleSystem __instance)
        //    {
        //        if (MainP.MainBoss.BuffFind("B_Koakuma_Boss_Library") && __instance.FogTurnText.text != null)
        //        {
        //            __instance.FogTurnText.text = null;
        //            Transform parent = __instance.FogTurnText.transform.parent;
        //            string text = CustomMethods.KoakumaLanguage("Battle/Description/LibraryTurn_Des");
        //            parent.GetComponent<SimpleTooltip>().TooltipString = text;
        //            parent.GetComponent<SimpleTooltip>().ToolTipString_l2 = text;
        //            //parent.GetComponent<Image>().sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(ModManager.getModInfo("Koakuma")
        //            //   .assetInfo.ImageFromAsset("koakumaunityassetbundle", "Assets/ModAssets/Koakuma_SmallPictures/MagicBook.png"), AddressableLoadManager.ManageType.None);
        //        }
        //    }
        //    private static BV_Koakuma_Boss _MainP;
        //
        //    static BV_Koakuma_Boss MainP
        //    {
        //        get
        //        {
        //            if (_MainP != null)
        //            {
        //                return _MainP;
        //            }
        //            if (BattleSystem.instance == null)
        //            {
        //                return null;
        //            }
        //            if (BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>() != null)
        //            {
        //                _MainP = BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>();
        //                return _MainP;
        //            }
        //            //else
        //            //{
        //            //    BattleSystem.instance.BattleValues.Add(new BV_Koakuma_Boss());
        //            //}
        //            return null;
        //        }
        //    }
        //}
    }
}