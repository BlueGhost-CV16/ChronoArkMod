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
using Dialogical;
using ChronoArkMod.ModData.Settings;
namespace CirnoAndDaiyousei
{
    /// <summary>
    /// 纷乱冰雨
    /// 战斗开始和每回合开始时对所有敌人施加1层[寒气]。
    /// </summary>
    public class B_LettyWhiterock_P_1 : Buff, IP_BuffAddAfter, IP_PlayerTurn, IP_BattleStart_UIOnBefore, IP_Dead
    {
        private bool Ones = false;
        private bool turn = false;
        private int max_normal = 32;
        private int max_hard = 32;
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", this.max_normal.ToString()).Replace("&b", this.max_hard.ToString());
        }
        public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
        {
            int num = 0;
            foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            {
                num += battleChar.BuffReturn("B_LettyWhiterock_T_0")?.StackNum ?? 0;
            }
            int char_count = BattleSystem.instance.AllyList.Count;
            this.max_normal = char_count * 8;
            this.max_hard = char_count * 8;
            int Max = SaveManager.Difficalty >= 2 ? this.max_hard : this.max_normal;
            if (num >= Max && !turn && !this.BChar.BuffFind("B_LettyWhiterock_R_S_0"))
            {
                turn = true;
                List<BattleChar> list = new List<BattleChar>();
                Skill skill = Skill.TempSkill("S_LettyWhiterock_R_0", this.BChar, this.BChar.MyTeam);
                list.AddRange((this.BChar as BattleEnemy).Ai.TargetSelect(skill));
                BattleSystem.instance.EnemyCastEnqueue(this.BChar as BattleEnemy, skill, list, BattleSystem.instance.AllyTeam.TurnActionNum + 1, false);
                BattleSystem.DelayInput(this.Change1());
            }
        }
        public void Turn()
        {
            turn = false;
        }
        private static ModLocalizationInfo DaiyouseiInfo = ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo;
        private static string DaiyouseiLanguage(string text)
        {
            return DaiyouseiInfo.SystemLocalizationUpdate(text);
        }
        public void BattleStartUIOnBefore(BattleSystem Ins)
        {
            BattleSystem.DelayInput(this.Start1());
        }
        public IEnumerator Start1()
        {
            if (Daiyousei != null && Cirno != null)
            {
                yield return new WaitForSecondsRealtime(1f);
                yield return BattleText.InstBattleTextAlly_Co(Cirno, DaiyouseiLanguage("BattleDia/LettyWhiterock/Special/Start1"));
                yield return BattleText.InstBattleTextAlly_Co(Daiyousei, DaiyouseiLanguage("BattleDia/LettyWhiterock/Special/Start2"));
                yield return BattleText.InstBattleText_Co(Letty, DaiyouseiLanguage("BattleDia/LettyWhiterock/Special/Start3"), targetlook: true, NoWaitText: true);
                yield return BattleText.InstBattleText_Co(Letty, DaiyouseiLanguage("BattleDia/LettyWhiterock/Special/Start4"), NoWaitText: true);
                yield return BattleText.InstBattleTextAlly_Co(Cirno, DaiyouseiLanguage("BattleDia/LettyWhiterock/Special/Start5"));
                yield return BattleText.InstBattleText_Co(Letty, DaiyouseiLanguage("BattleDia/LettyWhiterock/Special/Start6"), NoWaitText: true);
                yield return BattleText.InstBattleText_Co(Letty, DaiyouseiLanguage("BattleDia/LettyWhiterock/Special/Start7"), NoWaitText: true);
            }
            else
            {
                yield return new WaitForSecondsRealtime(1f);
                yield return BattleText.InstBattleText_Co(Letty, DaiyouseiLanguage("BattleDia/LettyWhiterock/Normal/Start1"), targetlook: true, NoWaitText: true);
            }
            MasterAudio.SetBusVolumeByName("BGM", 1f);
            MasterAudio.PlaySound("Letty_Normal", 0.8f);
        }
        public IEnumerator Change1()
        {
            if (!Ones)
            {
                MasterAudio.StopBus("BGM");
                MasterAudio.StopBus("BattleBGM");
                MasterAudio.FadeBusToVolume("BGM", 1f, 1f, null, false, false);
                MasterAudio.FadeBusToVolume("BattleBGM", 0f, 0.5f, null, false, false);
                yield return BattleText.InstBattleText_Co(Letty, DaiyouseiLanguage("BattleDia/LettyWhiterock/Normal/Change1"), NoWaitText: true);
                yield return BattleText.InstBattleText_Co(Letty, DaiyouseiLanguage("BattleDia/LettyWhiterock/Normal/Change2"), NoWaitText: true);
                MasterAudio.PlaySound("Letty_Cold", 0.8f);
            }
            if (Daiyousei != null && Cirno != null)
            {
                if (ModManager.getModInfo("CirnoAndDaiyousei").GetSetting<ToggleSetting>("LettyWhiterock_Awoke").Value || this.testmode || !SaveManager.IsUnlock("Cirno_Explorer") || !SaveManager.IsUnlock("Daiyousei_Hope"))
                {
                    Dialogue MainDialogue = null;
                    string MainDialoguePath = ModManager.getModInfo("CirnoAndDaiyousei").assetInfo.ObjectFromAsset<DialogueTree>("cirnoanddaiyouseiunityassetbundle", "Assets/ModAssets/ModDialogues/CirnoAndDaiyousei_LettyAwoke.asset");
                    DialogueTree MainDialogueTree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(MainDialoguePath, AddressableLoadManager.ManageType.EachStage);
                    //Debug.Log(MainDialogueTree != null);
                    if (MainDialogueTree != null)
                    {
                        MainDialogue = SaveManager.DialoguePlay(MainDialogueTree);
                        //MainDialogue.DialogueEnd.RemoveAllListeners();
                        MainDialogue.DialogueEnd.AddListener(delegate ()
                        {
                            PlayData.IsSkip = false;
                            this.Awoke();
                            //UnityEngine.Object.Destroy(MainDialogue.gameObject);
                        });
                    }
                }
                else
                {
                    this.Awoke();
                }
                //BattleSystem.DelayDialogueInput(this.Awoke());
                //MasterAudio.PlaySound("LettyWhiterock_Awoke", 0.8f);
                //yield return new WaitForSecondsRealtime(1f);
                //yield return BattleText.InstBattleTextAlly_Co(Cirno, DaiyouseiLanguage("BattleDia/LettyWhiterock/Special/Start1"));
                //yield return BattleText.InstBattleTextAlly_Co(Daiyousei, DaiyouseiLanguage("BattleDia/LettyWhiterock/Special/Start2"));
                //yield return BattleText.InstBattleText_Co(LettyWhiterock, DaiyouseiLanguage("BattleDia/LettyWhiterock/Special/Start3"), targetlook: true);
                //yield return BattleText.InstBattleText_Co(LettyWhiterock, DaiyouseiLanguage("BattleDia/LettyWhiterock/Special/Start4"));
                //yield return BattleText.InstBattleTextAlly_Co(Daiyousei, DaiyouseiLanguage("BattleDia/LettyWhiterock/Special/Start5"));
            }
        }
        private void Awoke()
        {
            if (!Ones)
            {
                MasterAudio.StopBus("BGM");
                MasterAudio.StopBus("BattleBGM");
                MasterAudio.FadeBusToVolume("BGM", 1f, 1f, null, false, false);
                MasterAudio.FadeBusToVolume("BattleBGM", 0f, 0.5f, null, false, false);
                MasterAudio.PlaySound("Letty_Awoke", 0.8f);
                if (!SaveManager.IsUnlock("Cirno_Explorer") || !SaveManager.IsUnlock("Daiyousei_Hope"))
                {
                    Skin_unlock = true;
                }
                if (!CharacterSkinData.SkinCheck(ModItemKeys.Character_Cirno) || CharacterSkinData.GetEnableSkinData("Cirno").skinKey != "Cirno_Explorer")
                {
                    ImageChange(Cirno, "Cirno");
                    Cirno.BuffAdd("B_Cirno_Explorer_Tem", Cirno);
                }
                if (!CharacterSkinData.SkinCheck(ModItemKeys.Character_Daiyousei) || CharacterSkinData.GetEnableSkinData("Daiyousei").skinKey != "Daiyousei_Hope")
                {
                    ImageChange(Daiyousei, "Daiyousei");
                    Daiyousei.BuffAdd("B_Daiyousei_Hope_Tem", Daiyousei);
                    Skill skill = Skill.TempSkill("S_Daiyousei_R_Ex", Daiyousei, Daiyousei.MyTeam);
                    skill.isExcept = true;
                    BattleSystem.instance.AllyTeam.Add(skill, true);
                }
            }
            this.Ones = true;
        }
        private void ImageChange(BattleChar changer, string type)
        {
            //string text = "Assets/Meirin/HoanMeirin_" + type + ".prefab";
            //if (ModManager.getModInfo("HoanMeirin").assetInfo.GetAssetBundle("meirin_main").Contains(text))
            //{
            //    string text2 = ModManager.getModInfo("HoanMeirin").assetInfo.ObjectFromAsset<GameObject>("meirin_main", text);
            //    this.BChar.Info.GetData.FaceOriginChar_Path = text2;
            //    this.BChar.Info.GetData.BattleChar_Path = text2;
            //}
            GDEImageDatasData gdeimageDatasData = new GDEImageDatasData(this.Dict[type]);
            AddressableLoadManager.LoadAsyncAction(gdeimageDatasData.Sprites_Path[0], AddressableLoadManager.ManageType.Character, changer.UI.CharImage.GetComponent<Image>());
        }
        public void Dead()
        {
            if (Skin_unlock)
            {
                if (!SaveManager.IsUnlock("Cirno_Explorer"))
                {
                    SaveManager.NowData.unlockList.UnlockItems.Add("Cirno_Explorer");
                }
                if (!SaveManager.IsUnlock("Daiyousei_Hope"))
                {
                    SaveManager.NowData.unlockList.UnlockItems.Add("Daiyousei_Hope");
                }
            }
        }
        private readonly Dictionary<string, string> Dict = new Dictionary<string, string>
        {
            {
                "Cirno",
                "Cirno_Image"
            },
            {
                "Daiyousei",
                "Daiyousei_Image"
            }
        };
        private readonly BattleEnemy Letty = BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == "Boss_LettyWhiterock");
        private readonly BattleChar Daiyousei = BattleSystem.instance.AllyList.Find((BattleAlly a) => a.Info.KeyData == "Daiyousei");
        private readonly BattleChar Cirno = BattleSystem.instance.AllyList.Find((BattleAlly a) => a.Info.KeyData == "Cirno");
        private bool Skin_unlock = false;
        private readonly bool testmode = false;
    }
}