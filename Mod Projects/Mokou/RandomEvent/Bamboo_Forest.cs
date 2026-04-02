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
using Dialogical;
using ChronoArkMod.ModData.Settings;
using ChronoArkMod.ModData;
namespace Mokou
{
	/// <summary>
	/// 迷途竹林
	/// 一片茂密的竹林，竹子都倾斜地生长着。扭曲之地里怎么会有怎么一片竹林存在？
	/// Button
	/// 跟着圆月的指引，往面向月亮的方向前行。
	/// 妹红：“这里是，迷途竹林？我对这里熟，就让我来带路吧”
	/// ButtonToolTip
	/// </summary>
    public class Bamboo_Forest:RandomEventBaseScript
    {
        public override void EventInit()
        {
            base.EventInit();
            Mokou_isTeam = false;
            this.m = UnityEngine.Object.FindObjectOfType<MiniBossObject>();
            this.s = UnityEngine.Object.FindObjectOfType<Stage1Events>();
            for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
            {
                if (PlayData.TSavedata.Party[i].KeyData == "Mokou")
                {
                    Mokou_isTeam = true;
                    return;
                }
            }
        }
        public override void EventOpen()
        {
            base.EventOpen();
            if (this.m == null || this.s == null)
            {
                this.m = UnityEngine.Object.FindObjectOfType<MiniBossObject>();
                this.s = UnityEngine.Object.FindObjectOfType<Stage1Events>();
            }
            if (this.m != null)
            {
                if (this.m.BossClear && SaveManager.NowData.storydata.MainStoryProgress >= 4)
                {
                    base.ChangeDesc(this.MyUI.MainEventData.OrderStrings[1], true);
                }
                else if (this.m.BossClear && SaveManager.NowData.storydata.MainStoryProgress >= 8)
                {
                    base.ChangeDesc(this.MyUI.MainEventData.OrderStrings[2], true);
                }
                else if (Mokou_isTeam)
                {
                    this.ButtonOff(0);
                    return;
                }
                else
                {
                    this.ButtonOff(1);
                    return;
                }
            }
            else if(this.s != null)
            {
                if (this.s.BossClear && SaveManager.NowData.storydata.MainStoryProgress >= 4)
                {
                    base.ChangeDesc(this.MyUI.MainEventData.OrderStrings[1], true);
                }
                else if (this.s.BossClear && SaveManager.NowData.storydata.MainStoryProgress >= 8)
                {
                    base.ChangeDesc(this.MyUI.MainEventData.OrderStrings[2], true);
                }
                else if (Mokou_isTeam)
                {
                    this.ButtonOff(0);
                    return;
                }
                else
                {
                    this.ButtonOff(1);
                    return;
                }
            }
            else
            {
                if (SaveManager.NowData.storydata.MainStoryProgress >= 8)
                {
                    base.ChangeDesc(this.MyUI.MainEventData.OrderStrings[2], true);
                }
                else
                {
                    base.ChangeDesc(this.MyUI.MainEventData.OrderStrings[1], true);
                }
            }
            
        }
        public override void UseButton1()
        {
            UIManager.inst.StartCoroutine(this.Co_OnlyEvent());
        }
        public override void UseButton2()
        {
            if (testmode || (SaveManager.NowData.statistics.GetCharData("Mokou").FriendshipLV >= 3 && !MokouSaveManager.instance.Kaguya_Dia))
            {
                UIManager.inst.StartCoroutine(this.Co_MokouDia());
            }
            else
            {
                UIManager.inst.StartCoroutine(this.Co_OnlyEvent());
            }
        }
        private IEnumerator Co_OnlyEvent()
        {
            yield return new WaitForSeconds(1f);
            this.BattleStart();
            yield break;
        }
        private IEnumerator Co_MokouDia()
        {
            yield return new WaitForSeconds(1f);
            Dialogue MainDialogue = null;
            string MainDialoguePath = ModManager.getModInfo("Mokou").assetInfo.
              ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_BambooForest.asset");
            DialogueTree MainDialogueTree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(MainDialoguePath, AddressableLoadManager.ManageType.EachStage);
            //Debug.Log(MainDialogueTree != null);
            if (MainDialogueTree != null)
            {
                MainDialogue = SaveManager.DialoguePlay(MainDialogueTree);
                MainDialogue.DialogueEnd.RemoveAllListeners();
                MainDialogue.DialogueEnd.AddListener(delegate ()
                {
                    PlayData.IsSkip = false;
                    this.BattleStart();
                    //UnityEngine.Object.Destroy(MainDialogue.gameObject);
                });
            }
            //GameObject StorySound = AddressableLoadManager.Instantiate("Assets/UI/StoryReplayV2/StorySounds.prefab",
            //  AddressableLoadManager.ManageType.EachStage);
            //DialogueTree dialogueTreePath_BambooForest = MokouDialogue.Dia_BambooForest.DialogueTreePath_BambooForest;
            //Dialogue MainDialogue = null;
            //MainDialogue = AddressableLoadManager.Instantiate("Assets/Map/StoryDialogue/DLCDialogue_Shiranui.prefab",
            //  AddressableLoadManager.ManageType.EachStage).GetComponent<Dialogue>();
            //MainDialogue.tree = dialogueTreePath_BambooForest;
            //MainDialogue.DialogueEnd.RemoveAllListeners();
            //MainDialogue.DialogueEnd.AddListener(delegate ()
            //{
            //    PlayData.IsSkip = false;
            //    this.BattleStart();
            //    UnityEngine.Object.Destroy(MainDialogue.gameObject);
            //});
            //this.MyUI.gameObject.SetActive(false);
            MasterAudio.FadeBusToVolume("FieldBGM", 0f, 0.5f, null, false, false);
            MasterAudio.FadeBusToVolume("3DSE", 0f, 0.5f, null, false, false);
            yield break;
        }
        private void BattleStart()
        {
            base.ChangeDesc(this.MyUI.MainEventData.OrderStrings[0], true);
            base.EventDisable();
            FieldSystem.instance.BattleAfterDelegate = new FieldSystem.BattleAfterDel(this.AfterBattle);
            FieldSystem.instance.BattleStart(new GDEEnemyQueueData("Queue_Kaguya"),
              GDEItemKeys.BattleMaps_BattleMap_Snow, true, false, "", "", false);
            UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
        }
        //private void BattleStart1()
        //{
        //    base.ChangeDesc(this.MyUI.MainEventData.OrderStrings[0], true);
        //    base.EventDisable();
        //    FieldSystem.instance.BattleAfterDelegate = new FieldSystem.BattleAfterDel(this.AfterBattle1);
        //    FieldSystem.instance.BattleStart(new GDEEnemyQueueData("Queue_Kaguya"),
        //      GDEItemKeys.BattleMaps_BattleMap_Snow, true, false, "", "", false);
        //    UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
        //}
        private void AfterBattle()
        {
            FieldSystem.DelayInput(this.Co_AfterBattle());
        }
        //private void AfterBattle1()
        //{
        //    FieldSystem.DelayInput(this.Co_AfterBattle1());
        //}
        private IEnumerator Co_AfterBattle()
        {
            this.MyUI.Delete();
            while (GameObject.FindGameObjectWithTag("BattleStop"))
            {
                yield return null;
            }
            if (this.m != null)
            {
                this.m.BossClear = true;
            }
            else if (this.s != null)
            {
                this.s.BossClear = true;
            }
            yield return new WaitForSeconds(1f);
            yield break;
        }
        //private IEnumerator Co_AfterBattle1()
        //{
        //    //this.MyUI.Delete();
        //    yield return new WaitForSeconds(1f);
        //    while (GameObject.FindGameObjectWithTag("BattleStop"))
        //    {
        //        yield return null;
        //    }
        //    yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
        //    bool soundFade = false;
        //    MasterAudio.FadeBusToVolume("FieldBGM", 0f, 0.5f, null, false, false);
        //    MasterAudio.FadeBusToVolume("3DSE", 0f, 0.5f, null, false, false);
        //    Dialogue MainDialogue = null;
        //    string MainDialoguePath = ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_BambooForest_After.asset");
        //    DialogueTree MainDialogueTree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(MainDialoguePath, AddressableLoadManager.ManageType.EachStage);
        //    //Debug.Log(MainDialogueTree != null);
        //    if (MainDialogueTree != null)
        //    {
        //        MainDialogue = SaveManager.DialoguePlay(MainDialogueTree);
        //        MainDialogue.DialogueEnd.RemoveAllListeners();
        //        MainDialogue.DialogueEnd.AddListener(delegate ()
        //        {
        //            PlayData.IsSkip = false;
        //            MokouSaveManager.instance.KaguyaDia_Save();
        //            soundFade = true;
        //            //SaveManager.FriendShipItemAdd("");
        //            //this.BattleStart1();
        //            //UnityEngine.Object.Destroy(MainDialogue.gameObject);
        //        });
        //    }
        //    if (this.m != null)
        //    {
        //        this.m.BossClear = true;
        //    }
        //    else if (this.s != null)
        //    {
        //        this.s.BossClear = true;
        //    }
        //    yield return new WaitUntil(() => soundFade);
        //    yield return new WaitForSeconds(4f);
        //    this.MyUI.Delete();
        //    yield return new WaitForSeconds(1f);
        //    //MasterAudio.PlaySound("3st_field_loop", 1f, null, 0f, null, null, false, false);
        //    MasterAudio.FadeBusToVolume("FieldBGM", 1f, 0.5f, null, false, false);
        //    MasterAudio.FadeBusToVolume("3DSE", 1f, 0.5f, null, false, false);
        //    yield break;
        //}
        public override bool SpacialApp()
        {
            return SaveManager.NowData.storydata.MainStoryProgress >= 8
              && !ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Kaguya_Battle").Value
              && PlayData.SpalcialRule != GDEItemKeys.SpecialRule_SR_Solo;
        }
        public bool Mokou_isTeam;
        private MiniBossObject m;
        private Stage1Events s;
        private readonly bool testmode = false;
    }
}