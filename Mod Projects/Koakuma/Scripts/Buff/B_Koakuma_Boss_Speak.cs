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
using static Koakuma.Koakuma_Plugin;
using UnityStandardAssets.ImageEffects;
using ChronoArkMod.ModData.Settings;
using Dialogical;
namespace Koakuma
{
    /// <summary>
    /// 迅捷剑技
    /// 队伍每抽取6个技能，吟唱1本魔法书（添加一次随机魔法书行动）。
    /// 自身倒计时栏中每有1次行动，受到的伤害降低15%。
    /// </summary>
    public class B_Koakuma_Boss_Speak : Buff, IP_Dead, IP_BattleStart_UIOnBefore, IP_BattleEnd, IP_PlayerTurn
    {
        private BV_Koakuma_Boss _MainP;
        bool Koakuma_isTeam = false;
        Character Koakuma_char;
        bool Patchouli_isTeam = false;
        Character Patchouli_char;
        bool FogDia = false; 
        bool LastHitDia = false;
        bool EndDia = false;
        //bool trueEnd_Next = false;
        BV_Koakuma_Boss MainP
        {
            get
            {
                if (this._MainP != null)
                {
                    return this._MainP;
                }
                if (BattleSystem.instance == null || this.BChar == null)
                {
                    return null;
                }
                if (BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>() != null)
                {
                    _MainP = BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>();
                    _MainP.MainBoss = this.BChar;
                    return _MainP;
                }
                else
                {
                    BattleSystem.instance.BattleValues.Add(new BV_Koakuma_Boss());
                    _MainP.MainBoss = this.BChar;
                }
                return null;
            }
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            if (BattleSystem.instance != null)
            {
                if (BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>() == null)
                {
                    //Debug.Log("新建BV");
                    BattleSystem.instance.BattleValues.Add(new BV_Koakuma_Boss());
                }
                _MainP = BattleSystem.instance.GetBattleValue<BV_Koakuma_Boss>();
                _MainP.MainBoss = this.BChar;
            }
            Character koakuma = PlayData.TSavedata.Party.Find((Character a) => a.KeyData == "Koakuma");
            if (koakuma != null)
            {
                Koakuma_isTeam = true;
                Koakuma_char = koakuma;
            }
            if (ModManager.IsModEnabled("Patchouli") || ModManager.IsModEnabled("PatchouliKnowledge"))
            {
                Character patchouli = PlayData.TSavedata.Party.Find((Character a) => a.KeyData == "Patchouli" || a.KeyData == "PatchouliKnowledge");
                if (patchouli != null)
                {
                    Patchouli_isTeam = true;
                    Patchouli_char = patchouli;
                }
            }
        }
        public void BattleStartUIOnBefore(BattleSystem Ins)
        {
            Time.timeScale = 1f;
            MasterAudio.StopBus("BGM");
            MasterAudio.SetBusVolumeByName("BGM", 1f);
            Ins.ObjectCamera.GetComponent<ScreenOverlay>().enabled = false;
            BattleSystem.DelayInput(this.BattleStart_Speak());
        }
        public void BattleEnd()
        {
            BattleSystem.instance.ObjectCamera.GetComponent<ScreenOverlay>().enabled = true;
        }
        public void Turn()
        {
            int turn = BattleSystem.instance.TurnNum;
            int fog = BattleSystem.instance.FogTurn;
            if (!FogDia && turn >= fog - 4)
            {
                FogDia = true;
                BattleSystem.DelayInput(this.FogDia_Speak());
            }
            else if (!LastHitDia && turn >= fog - 1)
            {
                LastHitDia = true;
                BattleSystem.DelayInput(this.LastHitDia_Speak());

            }
            else if (!EndDia && turn >= fog || TestMode)
            {
                EndDia = true;
                BattleSystem.DelayInput(this.EndDia_Speak());

            }
            if (turn >= fog && MainP.BookAdd && (!Koakuma_isTeam || !Patchouli_isTeam) &&
                BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a.MySkill.KeyID == "S_Koakuma_Boss_13") == null)
            {
                MainP.BookAdd = false;
                BattleSystem.DelayInputAfter(this.Del());
            }
        }
        IEnumerator BattleStart_Speak()
        {
            if (Koakuma_isTeam && Patchouli_isTeam)
            {
                this.BChar.ParticleOut(Skill.TempSkill("S_Koakuma_TempSkill_0", this.BChar, this.BChar.MyTeam), Patchouli_char.GetBattleChar);
                for (int i = 0; i < 14; i++)
                {
                    switch (i)
                    {
                        case 0:
                        case 2:
                        case 4:
                        case 11:
                            yield return BattleText.InstBattleTextAlly_Co(Koakuma_char.GetBattleChar, CustomMethods.KoakumaLanguage("BattleDia/TrueEndMode/Start_" + i.ToString()));
                            break;
                        case 3:
                        case 7:
                        case 8:
                        case 9:
                        case 10:
                        case 12:
                        case 13:
                            yield return BattleText.InstBattleText_Co(this.BChar, CustomMethods.KoakumaLanguage("BattleDia/TrueEndMode/Start_" + i.ToString()), true, 0, 0f, true);
                            break;
                        case 1:
                        case 5:
                        case 6:
                            yield return BattleText.InstBattleTextAlly_Co(Patchouli_char.GetBattleChar, CustomMethods.KoakumaLanguage("BattleDia/TrueEndMode/Start_" + i.ToString()));
                            break;
                    }
                }
                MasterAudio.PlaySound("BGM_Koakuma_TrueEndMode");
            }
            else if (Koakuma_isTeam)
            {
                for (int i = 0; i < 6; i++)
                {
                    switch (i)
                    {
                        case 0:
                        case 1:
                        case 3:
                        case 4:
                            yield return BattleText.InstBattleText_Co(this.BChar, CustomMethods.KoakumaLanguage("BattleDia/KoakumaMode/Start_" + i.ToString()), true, 0, 0f, true);
                            break;
                        case 2:
                        case 5:
                            yield return BattleText.InstBattleTextAlly_Co(Koakuma_char.GetBattleChar, CustomMethods.KoakumaLanguage("BattleDia/KoakumaMode/Start_" + i.ToString()));
                            break;
                    }
                }
                MasterAudio.PlaySound("BGM_Koakuma_KoakumaMode");
            }
            else if (Patchouli_isTeam)
            {
                for (int i = 0; i < 11; i++)
                {
                    switch (i)
                    {
                        case 0:
                        case 2:
                        case 3:
                        case 5:
                        case 6:
                        case 9:
                        case 10:
                            yield return BattleText.InstBattleText_Co(this.BChar, CustomMethods.KoakumaLanguage("BattleDia/PatchouliMode/Start_" + i.ToString()), true, 0, 0f, true);
                            break;
                        case 1:
                        case 4:
                        case 7:
                        case 8:
                            yield return BattleText.InstBattleTextAlly_Co(Patchouli_char.GetBattleChar, CustomMethods.KoakumaLanguage("BattleDia/PatchouliMode/Start_" + i.ToString()));
                            break;
                    }
                }
                MasterAudio.PlaySound("BGM_Koakuma_PatchouliMode");
            }
            else
            {
                for (int i = 0; i < 5; i++)
                {
                    yield return BattleText.InstBattleText_Co(this.BChar, CustomMethods.KoakumaLanguage("BattleDia/NormalMode/Start_" + i.ToString()), true, 0, 0f, true);
                }
                if (!ModManager.getModInfo("Koakuma").GetSetting<ToggleSetting>("Koakuma_Music").Value)
                {
                    MasterAudio.PlaySound("BGM_Koakuma_KoakumaMode");
                }
                else
                {
                    MasterAudio.PlaySound("BGM_Koakuma_TrueEndMode");
                }
            }
            yield break;
        }
        IEnumerator FogDia_Speak()
        {
            if (Koakuma_isTeam && Patchouli_isTeam)
            {
                for (int i = 0; i < 5; i++)
                {
                    switch (i)
                    {
                        case 0:
                        case 1:
                            yield return BattleText.InstBattleText_Co(this.BChar, CustomMethods.KoakumaLanguage("BattleDia/TrueEndMode/FogDia_" + i.ToString()), true, 0, 0f, true);
                            break;
                        case 2:
                            yield return BattleText.InstBattleTextAlly_Co(Koakuma_char.GetBattleChar, CustomMethods.KoakumaLanguage("BattleDia/TrueEndMode/FogDia_" + i.ToString()));
                            break;
                        case 3:
                        case 4:
                            yield return BattleText.InstBattleTextAlly_Co(Patchouli_char.GetBattleChar, CustomMethods.KoakumaLanguage("BattleDia/TrueEndMode/FogDia_" + i.ToString()));
                            break;
                    }
                }
            }
            else if (Koakuma_isTeam)
            {
                for (int i = 0; i < 4; i++)
                {
                    switch (i)
                    {
                        case 0:
                        case 1:
                            yield return BattleText.InstBattleText_Co(this.BChar, CustomMethods.KoakumaLanguage("BattleDia/KoakumaMode/FogDia_" + i.ToString()), true, 0, 0f, true);
                            break;
                        case 2:
                        case 3:
                            yield return BattleText.InstBattleTextAlly_Co(Koakuma_char.GetBattleChar, CustomMethods.KoakumaLanguage("BattleDia/KoakumaMode/FogDia_" + i.ToString()));
                            break;
                    }
                }
            }
            else if (Patchouli_isTeam)
            {
                for (int i = 0; i < 5; i++)
                {
                    switch (i)
                    {
                        case 0:
                        case 1:
                            yield return BattleText.InstBattleText_Co(this.BChar, CustomMethods.KoakumaLanguage("BattleDia/PatchouliMode/FogDia_" + i.ToString()), true, 0, 0f, true);
                            break;
                        case 2:
                        case 3:
                        case 4:
                            yield return BattleText.InstBattleTextAlly_Co(Patchouli_char.GetBattleChar, CustomMethods.KoakumaLanguage("BattleDia/PatchouliMode/FogDia_" + i.ToString()));
                            break;
                    }
                }
            }
            else
            {
                for (int i = 0; i < 4; i++)
                {
                    switch (i)
                    {
                        case 0:
                        case 1:
                            yield return BattleText.InstBattleText_Co(this.BChar, CustomMethods.KoakumaLanguage("BattleDia/NormalMode/FogDia_" + i.ToString()), true, 0, 0f, true);
                            break;
                        case 2:
                        case 3:
                            yield return BattleText.InstBattleTextAlly_Co(BattleSystem.instance.LucyFaceTextPosition.transform.position,
                                CustomMethods.KoakumaLanguage("BattleDia/NormalMode/FogDia_" + i.ToString()));
                            break;
                    }
                }
            }
            yield break;
        }
        IEnumerator LastHitDia_Speak()
        {
            if (Koakuma_isTeam && Patchouli_isTeam)
            {
                for (int i = 0; i < 3; i++)
                {
                    switch (i)
                    {
                        case 0:
                            yield return BattleText.InstBattleText_Co(this.BChar, CustomMethods.KoakumaLanguage("BattleDia/TrueEndMode/LastHitDia_" + i.ToString()), true, 0, 0f, true);
                            break;
                        case 1:
                            yield return BattleText.InstBattleTextAlly_Co(Patchouli_char.GetBattleChar, CustomMethods.KoakumaLanguage("BattleDia/TrueEndMode/LastHitDia_" + i.ToString()));
                            break;
                        case 2:
                            yield return BattleText.InstBattleTextAlly_Co(Koakuma_char.GetBattleChar, CustomMethods.KoakumaLanguage("BattleDia/TrueEndMode/LastHitDia_" + i.ToString()));
                            break;
                    }
                }
            }
            else
            {
                yield return BattleText.InstBattleText_Co(this.BChar, CustomMethods.KoakumaLanguage("BattleDia/NormalMode/LastHitDia_0"), true, 0, 0f, true);
            }
            yield break;
        }
        IEnumerator EndDia_Speak()
        {
            if (Koakuma_isTeam && Patchouli_isTeam || TestMode)
            {
                if (Koakuma_char.GetBattleChar.IsDead)
                {
                    Koakuma_char.GetBattleChar.IsDead = false;
                    Koakuma_char.GetBattleChar.HP = 1;
                }
                //if (Patchouli_char.GetBattleChar.IsDead)
                //{
                //    Patchouli_char.GetBattleChar.IsDead = false;
                //    Patchouli_char.GetBattleChar.HP = 1;
                //}
                MasterAudio.FadeBusToVolume("BGM", 0f, 20f, null, false, false);
                //MasterAudio.StopBus("BGM");
                Dialogue MainDialogue = null;
                string MainDialoguePath = CustomMethods.KoakumaObject<DialogueTree>("Assets/ModAssets/ModDialogues/FS_Koakuma_TrueEnd.asset");
                //    ModManager.getModInfo("Koakuma").assetInfo.ObjectFromAsset<DialogueTree>("koakumaunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Koakuma_TrueEnd.asset");
                DialogueTree MainDialogueTree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(MainDialoguePath, AddressableLoadManager.ManageType.EachStage);
                if (MainDialogueTree != null)
                {
                    MainDialogue = SaveManager.DialoguePlay(MainDialogueTree);
                    MainDialogue.DialogueEnd.AddListener(delegate ()
                    {
                        BattleSystem.DelayInput(this.TrueEnd_Start());
                    });
                }
                else
                {
                    BattleSystem.DelayInput(this.TrueEnd_Start());
                }
            }
            else
            {
                yield return BattleText.InstBattleTextAlly_Co(BattleSystem.instance.LucyFaceTextPosition.transform.position,
                    CustomMethods.KoakumaLanguage("BattleDia/NormalMode/EndDia_0"));
            }
            yield break;
        }
        IEnumerator Del()
        {
            BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Koakuma_Boss_13", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), true);
            yield break;
        }
        public IEnumerator TrueEnd_Start()
        {
            BattleSystem.instance.BlackBackground.SetBackgroundDirect(0.5f, 1f);
            yield return new WaitForSecondsRealtime(1f);
            Skill skill = Skill.TempSkill("S_Koakuma_Boss_P_R", BChar, BChar.MyTeam);
            BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, BChar, UseButton: false, Debuff: false, Quick: true));
            //BattleSystem.DelayInputAfter(this.BackgroundOff());
            yield break;
        }
        public IEnumerator BackgroundOff()
        {
            BattleSystem.instance.BlackBackground.SetBackgroundDirectOff();
            Dialogue MainDialogue = null;
            string MainDialoguePath = CustomMethods.KoakumaObject<DialogueTree>("Assets/ModAssets/ModDialogues/FS_Koakuma_TrueEnd_0.asset");
            //    ModManager.getModInfo("Koakuma").assetInfo.ObjectFromAsset<DialogueTree>("koakumaunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Koakuma_TrueEnd_0.asset");
            DialogueTree MainDialogueTree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(MainDialoguePath, AddressableLoadManager.ManageType.EachStage);
            if (MainDialogueTree != null)
            {
                MainDialogue = SaveManager.DialoguePlay(MainDialogueTree);
                MainDialogue.DialogueEnd.AddListener(delegate ()
                {
                    BattleSystem.DelayInput(this.TrueEnd_Next());
                });
            }
            else
            {
                BattleSystem.DelayInput(this.TrueEnd_Next());
            }
            yield break;
        }
        public IEnumerator TrueEnd_Next()
        {
            //this.trueEnd_Next = true;
            if (BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a.MySkill.KeyID == "S_Koakuma_Boss_P_R_0") == null)
            {
                BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Koakuma_Boss_P_R_0", Koakuma_char.GetBattleChar, BattleSystem.instance.AllyTeam), true);
            }
            yield break;
        }
        //int fixed_count = 0;
        //public override void FixedUpdate()
        //{
        //    base.FixedUpdate();
        //    fixed_count++;
        //    if (fixed_count >= 200)
        //    {
        //        fixed_count = 0;
        //        if (trueEnd_Next && BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a.MySkill.KeyID == "S_Koakuma_Boss_P_R_0") == null)
        //        {
        //            BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Koakuma_Boss_P_R_0", Koakuma_char.GetBattleChar, BattleSystem.instance.AllyTeam), true);
        //        }
        //    }
        //}
        public void Dead()
        {
            if (Patchouli_isTeam)
            {
                UnlockWindow.Unlock("Unlock_Koakuma_Knight", SaveManager.NowData.unlockList.UnlockCharacter, "Koakuma_Knight", true, true);
            }
            for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Count; i++)
            {
                if (BattleSystem.instance.EnemyTeam.AliveChars_Vanish[i].Info.KeyData == "Enemy_Koakuma_GhostBook")
                {
                    BattleSystem.instance.EnemyTeam.AliveChars_Vanish[i].Dead(false, false);
                }
            }
            BattleSystem.instance.Reward.Clear();
            BattleSystem.instance.Reward.Add(ItemBase.GetItem("Item_Koakuma_SevenMagicStone", 1));
            BattleSystem.instance.Reward.Add(ItemBase.GetItem("Item_Koakuma_SevenMagicStone", 1));
            //BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_EquipPouch));
            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookLucy_Rare));
            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Soul, 5));
        }
        bool TestMode = false;
    }
}