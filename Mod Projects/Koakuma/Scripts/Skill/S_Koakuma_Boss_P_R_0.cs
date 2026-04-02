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
namespace Koakuma
{
    /// <summary>
    /// 「贤者之石的幻想图书馆」
    /// </summary>
    public class S_Koakuma_Boss_P_R_0 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.CanUseStun = true;
        }
        public override bool TargetSelectExcept(BattleChar ExceptTarget)
        {
            return !(ExceptTarget.Info.KeyData == ModItemKeys.Enemy_Koakuma_Boss);
        }
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            BattleSystem.DelayInput(this.Dia_Start());
        }
        IEnumerator Dia_Start()
        {
            yield return new WaitForSecondsRealtime(1f);
            Dialogue MainDialogue = null;
            string MainDialoguePath = CustomMethods.KoakumaObject<DialogueTree>("Assets/ModAssets/ModDialogues/FS_Koakuma_TrueEnd_1.asset");
            //    ModManager.getModInfo("Koakuma").assetInfo.ObjectFromAsset<DialogueTree>("koakumaunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Koakuma_TrueEnd_0.asset");
            DialogueTree MainDialogueTree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(MainDialoguePath, AddressableLoadManager.ManageType.EachStage);
            if (MainDialogueTree != null)
            {
                MainDialogue = SaveManager.DialoguePlay(MainDialogueTree);
                MainDialogue.DialogueEnd.AddListener(delegate ()
                {
                    BattleSystem.DelayInput(this.TrueEnd_Last());
                });
            }
            else
            {
                BattleSystem.DelayInput(this.TrueEnd_Last());
            }
            yield break;
        }
        IEnumerator TrueEnd_Last()
        {
            UnlockWindow.Unlock("Unlock_Koakuma_Knight", SaveManager.NowData.unlockList.UnlockCharacter, "Koakuma_Knight", true, true);
            BattleSystem.instance.Reward.Clear();
            BattleSystem.instance.Reward.Add(ItemBase.GetItem("Item_Koakuma_SevenMagicStone", 2));
            BattleSystem.instance.Reward.Add(ItemBase.GetItem("Item_Koakuma_SevenMagicStone", 1));
            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookLucy_Rare));
            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Soul, 5));
            BattleSystem.instance.StartCoroutine(BattleSystem.instance.StepStartEndBattle(BattleSystem.BattleEndType.ClearBattle));
            yield break;
        }
    }
}