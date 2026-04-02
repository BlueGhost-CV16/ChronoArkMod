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
namespace CirnoAndDaiyousei
{
    /// <summary>
    /// 无名的妖精公主
    /// </summary>
    public class B_Daiyousei_CirnoSpeek : Buff, IP_SomeOneDead
    {
        private bool Blue = false;
        private bool Pink = false;
        private bool Daiyousei = false;
        public void SomeOneDead(BattleChar DeadChar)
        {
            if (DeadChar.Info.KeyData == "Boss_Daiyousei_Blue")
            {
                Blue = true;
            }
            if (DeadChar.Info.KeyData == "Boss_Daiyousei_Pink")
            {
                Pink = true;
            }
            if (Blue && Pink && !Daiyousei)
            {
                Daiyousei = true;
                BattleSystem.DelayInput(this.Cirno_End());
            }
        }
        public IEnumerator Cirno_End()
        {
            //BattleChar Cirno = BattleSystem.instance.AllyList.Find((BattleAlly a) => a.Info.KeyData == "Cirno");
            yield return new WaitForSecondsRealtime(1f);
            Dialogue MainDialogue = null;
            string MainDialoguePath = ModManager.getModInfo("CirnoAndDaiyousei").assetInfo.ObjectFromAsset<DialogueTree>("cirnoanddaiyouseiunityassetbundle",
                "Assets/ModAssets/ModDialogues/CirnoAndDaiyousei_DaiyouseiSaved.asset");
            DialogueTree MainDialogueTree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(MainDialoguePath, AddressableLoadManager.ManageType.EachStage);
            Debug.Log(MainDialogueTree != null);
            if (MainDialogueTree != null)
            {
                MainDialogue = SaveManager.DialoguePlay(MainDialogueTree);
                //BattleSystem.DelayDialogueInput(this.Saved());
                //MainDialogue.DialogueEnd.RemoveAllListeners();
                MainDialogue.DialogueEnd.AddListener(delegate ()
                {
                    PlayData.IsSkip = false;
                    this.Saved();
                    //UnityEngine.Object.Destroy(MainDialogue.gameObject);
                });
            }   
            //yield return BattleText.InstBattleTextAlly_Co(Cirno, "大妖精！我们一起回去吧！");
            //yield return BattleText.InstBattleText_Co(this.BChar, "好！琪露诺酱！", true);
        }
        private void Saved()
        {
            this.BChar.Dead();
            UnlockWindow.Unlock("Unlock_Daiyousei", SaveManager.NowData.unlockList.UnlockCharacter, "Daiyousei", true, true);
            //yield return null;
        }
    }
}