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
using ChronoArkMod.ModData.Settings;
namespace Mokou
{
    public static class EX_ability_Mokou
    {
        public static bool LVCheck(BattleChar user)
        {
            if (Mokou_LV == null)
            {
                Mokou_LV = (user.Info.Passive as P_Mokou);
            }
            return Mokou_LV != null;
        }
        public static bool CheckEXburn(int burn, BattleChar user)
        {
            if (user.BuffFind("B_Mokou_T_1", false) == true)
            {
                if (user.BuffReturn("B_Mokou_T_1", false).StackNum >= burn)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        public static void UseEXburn(int burn, BattleChar user)
        {
            int num1 = 0;
            for (int i = 0; i < burn; i++)
            {
                if (user.BuffFind("B_Mokou_T_1", false))
                {
                    int dmg = user.BuffReturn("B_Mokou_T_1", false).Tick();
                    int num = user.BuffReturn("B_Mokou_T_1", false).StackNum;
                    int time = (int)user.BuffReturn("B_Mokou_T_1", false).BuffData.LifeTime;
                    num1 += dmg / num * time;
                    user.BuffReturn("B_Mokou_T_1", false).SelfStackDestroy();
                }
            }
            user.Damage(user, num1, false, true, true, 0, false, false, false);
        }
        public static IEnumerator _MokouRebirth(BattleChar user, bool SoundOn = true, bool Wait = false)
        {
            //while (BattleSystem.instance.ListWait || BattleSystem.instance.Particles.Count != 0 ||
            //  GameObject.FindGameObjectsWithTag("EffectView").Length != 0 ||
            //  GameObject.FindGameObjectsWithTag("Tutorial").Length != 0 || BattleSystem.instance.DelayWait)
            //{
            //    yield return new WaitForFixedUpdate();
            //}
            yield return new WaitForFixedUpdate();
            if ((user as BattleAlly).UI.gameObject.activeSelf)
            {
                EX_ability_Mokou.MokouRebirth(user, SoundOn, Wait);
            }
            else
            {
                (user as BattleAlly).ForceDead();
            }
            yield break;
        }
        public static void MokouRebirth(BattleChar user, bool SoundOn = true, bool Wait = false)
        {
            user.SimpleTextOut(ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/Mokou/Rebirth"));
            Debug.Log("复活！");
            EX_ability_Mokou.LVCheck(user);
            if (EX_ability_Mokou.LVCheck(user) && Mokou_LV.Mokou_Rebirth == Mokou_LV.Mokou_Rebirth_times_Ex - 1 && Mokou_LV.Mokou_First_3rd == true)
            {
                Debug.Log("已经不能再复活了！");
                BattleSystem.DelayInput(EX_ability_Mokou.Angry(user, Wait));
                Mokou_LV.Mokou_First_3rd = false;
                SoundOn = false;
            }
            if (SoundOn)
            {
                string text = "MokouRebirth";
                text += UnityEngine.Random.Range(1, 6).ToString();
                MasterAudio.PlaySound(text);
            }
            if ((user as BattleAlly).UI.gameObject.activeSelf)
            {
                user.UI.gameObject.SetActive(true);
            }
            user.BuffAdd("B_Mokou_0", user, false, 0, false, -1, false);
            user.Recovery = user.Info.get_stat.maxhp;
            user.HP = 1;
            user.Heal(user, (float)user.Info.get_stat.maxhp, false, true, null);
            for (int i = 0; i < user.Buffs.Count; i++)
            {
                if (user.Buffs[i].BuffData.Debuff && !user.Buffs[i].CantDisable)
                {
                    user.Buffs[i].SelfDestroy(false);
                }
            }
        }
        public static IEnumerator Angry(BattleChar user, bool Wait = false)
        {
            MasterAudio.FadeBusToVolume("BGM", 0f, 0.5f, null, false, false);
            MasterAudio.FadeBusToVolume("BattleBGM", 0f, 0.5f, null, false, false);
            if (Wait)
            {
                yield return new WaitForSecondsRealtime(2.8f);
            }
            MasterAudio.PlaySound("Mokou_angry", 2f, null, 0f, null, null, false, false);
            yield return BattleText.InstBattleTextAlly_Co(user, ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/Mokou/Angry1"), false);
            yield return BattleText.InstBattleTextAlly_Co(user, ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/Mokou/Angry2"), false);
            if (BattleSystem.instance.BossBattle)
            {
                MasterAudio.FadeBusToVolume("BattleBGM", 1f, 1f, null, false, false);
                PlaySoundResult PSR = MasterAudio.PlaySound("BattleBGM_Mokou_Angry", 1f, null, 0f, null, null, false, false);
                if (ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Mokou_Music_Loop").Value)
                {
                    PSR.ActingVariation.SoundFinished += BGMLoop;
                }
                else
                {
                    PSR.ActingVariation.SoundFinished += BGMEnd;
                }
            }
            else
            {
                MasterAudio.FadeBusToVolume("BGM", 1f, 1f, null, false, false);
                PlaySoundResult PSR = MasterAudio.PlaySound("BGM_Mokou_Angry", 1f, null, 0f, null, null, false, false);
                if (ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Mokou_Music_Loop").Value)
                {
                    PSR.ActingVariation.SoundFinished += BGMLoop;
                }
                else
                {
                    PSR.ActingVariation.SoundFinished += BGMEnd;
                }
            }
            yield return new WaitForSecondsRealtime(0.1f);
            yield break;
        }
        //public void BattleEnd()
        //{
        //    this.battleEnd = true;
        //    if (Mokou_First_3rd == false)
        //    {
        //        this.BGMEnd();
        //    }
        //}
        public static void BGMEnd()
        {
            if (BattleSystem.instance.BossBattle)
            {
                MasterAudio.StopBus("BattleBGM");
                MasterAudio.StopBus("BattleBGM");
                MasterAudio.FadeBusToVolume("BGM", 1f, 1f, null, false, false);
                MasterAudio.FadeBusToVolume("BattleBGM", 0f, 0.5f, null, false, false);
            }
            else
            {
                MasterAudio.StopBus("SE");
                MasterAudio.StopBus("SE");
                MasterAudio.FadeBusToVolume("BGM", 0f, 0.5f, null, false, false);
                MasterAudio.FadeBusToVolume("BattleBGM", 1f, 1f, null, false, false);
            }
        }
        //public void Dead()
        //{
        //    MasterAudio.PlaySound("Mokou_Dead", 2f, null, 0f, null, null, false, false);
        //    this.BGMEnd();
        //}
        public static void BGMLoop()
        {
            if (!Mokou_LV.battleEnd)
            {
                if (BattleSystem.instance.BossBattle)
                {
                    PlaySoundResult playSoundResult = new PlaySoundResult();
                    playSoundResult = MasterAudio.PlaySound("BattleBGM_Mokou_Angry", 0.8f, null, 0f, null, null, false, false);
                    playSoundResult.ActingVariation.SoundFinished += BGMLoop;
                }
                else
                {
                    PlaySoundResult playSoundResult = new PlaySoundResult();
                    playSoundResult = MasterAudio.PlaySound("BGM_Mokou_Angry", 0.8f, null, 0f, null, null, false, false);
                    playSoundResult.ActingVariation.SoundFinished += BGMLoop;
                }
            }
        }
        public static void Turn_ChackConundrum(int Phase, bool Complete)
        {
            switch (Phase)
            {
                case 0:
                    if (Complete)
                    {
                        foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
                        {
                            battleAlly.Heal(battleAlly, 8, false, true, null);
                        }
                        Conundrum_Complete();
                    }
                    else
                    {
                        foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
                        {
                            if (battleChar.Info.KeyData == "Kaguya")
                            {
                                battleChar.Heal(battleChar, (float)((double)battleChar.Info.get_stat.maxhp * 0.1), false, true, null);
                            }
                        }
                        Conundrum_Fail();
                    }
                    break;
                case 1:
                    if (Complete)
                    {
                        BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd("B_Kaguya_LucyD_2_Good", BattleSystem.instance.AllyTeam.LucyAlly, false, 0, false, -1, false);
                        Conundrum_Complete();
                    }
                    else
                    {
                        BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd("B_Kaguya_LucyD_2_Bad", BattleSystem.instance.AllyTeam.LucyAlly, false, 0, false, -1, false);
                        Conundrum_Fail();
                    }
                    break;
                case 2:
                    if (Complete)
                    {
                        foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
                        {
                            if (battleChar.BuffFind("B_Mokou_T_1"))
                            {
                                MasterAudio.PlaySound("SilverStein_Flear");
                                //Debug.Log("奖励，移除全队烧伤");
                                battleChar.BuffRemove("B_Mokou_T_1", false);
                            }
                        }
                        Conundrum_Complete();
                    }
                    else
                    {
                        foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
                        {
                            if (battleChar.Info.KeyData == "Kaguya")
                            {
                                foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
                                {
                                    //Debug.Log("失败，目标获得两层烧伤");
                                    battleAlly.BuffAdd("B_Mokou_T_1", battleChar, false, 0, false, -1, false);
                                    battleAlly.BuffAdd("B_Mokou_T_1", battleChar, false, 0, false, -1, false);
                                }
                                break;
                            }
                        }
                        Conundrum_Fail();
                    }
                    break;
                case 3:
                    if (Complete)
                    {
                        foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
                        {
                            if (battleChar.Info.KeyData == "Kaguya")
                            {
                                battleChar.BuffRemove("B_Kaguya_S_4_0", false);
                                break;
                            }
                        }
                        foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
                        {
                            foreach (Buff buff in battleAlly.GetBuffs(BattleChar.GETBUFFTYPE.CC, false, false))
                            {
                                //Debug.Log("奖励，清除所有友军的干扰减益");
                                buff.SelfDestroy();
                            }
                        }
                        Conundrum_Complete();
                    }
                    else
                    {
                        foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
                        {
                            if (battleChar.Info.KeyData == "Kaguya")
                            {
                                List<BattleChar> list = new List<BattleChar>();
                                foreach (BattleChar battleChar2 in BattleSystem.instance.AllyTeam.AliveChars)
                                {
                                    if (!battleChar2.Info.get_stat.Stun)
                                    {
                                        list.Add(battleChar2);
                                    }
                                }
                                if (list.Count > 0)
                                {
                                    BattleChar battleChar1 = list.Random(battleChar.GetRandomClass().Main);
                                    battleChar1.BuffAdd(GDEItemKeys.Buff_B_Common_Rest, battleChar, false, 999, false, -1, false);
                                    //Debug.Log("优先对不处于无法行动的目标施加不可抵抗的眩晕");
                                }
                                break;
                            }
                        }
                        Conundrum_Fail();
                    }
                    break;
            }
        }
        private static void Conundrum_Complete()
        {
            foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
            {
                if (battleChar.Info.KeyData == "Kaguya")
                {
                    battleChar.BuffAdd("B_Kaguya_Achieve", battleChar, false, 0, false, -1, false);
                    battleChar.SimpleTextOut(ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/Kaguya/Achieve"));
                }
            }
        }
        private static void Conundrum_Fail()
        {
            foreach (BattleChar battleChar in BattleSystem.instance.EnemyTeam.AliveChars)
            {
                if (battleChar.Info.KeyData == "Kaguya")
                {
                    battleChar.BuffAdd("B_Kaguya_Fail", battleChar, false, 0, false, -1, false);
                    battleChar.SimpleTextOut(ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/Kaguya/Fail"));
                }
            }
        }
        public static bool ChackConundrum(BattleChar user)
        {
            int Kaguya_Achieve = 0;
            int Kaguya_Fail = 0;
            if (user.BuffFind("B_Kaguya_Achieve", true))
            {
                Kaguya_Achieve = user.BuffReturn("B_Kaguya_Achieve", true).StackNum;
            }
            else
            {
                Kaguya_Achieve = 0;
            }
            if (user.BuffFind("B_Kaguya_Fail", true))
            {
                Kaguya_Fail = user.BuffReturn("B_Kaguya_Fail", true).StackNum;
            }
            else
            {
                Kaguya_Fail = 0;
            }
            if (Kaguya_Achieve > Kaguya_Fail)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static void CleanConundrum(BattleChar user)
        {
            user.BuffRemove("B_Kaguya_Achieve", true);
            user.BuffRemove("B_Kaguya_Fail", true);
        }
        public static P_Mokou Mokou_LV;
    }
}