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
using ChronoArkMod.ModEditor;
using ChronoArkMod.ModData.Settings;
using Dialogical;
namespace Mokou
{
	/// <summary>
	/// 蓬莱之躯
	/// 生命值无法降低到1以下。每当生命值降到1时，本回合内免疫伤害并将于下回合进入下一阶段。
	/// </summary>
    public class B_Kaguya_P:Buff, IP_TurnEnd, IP_PlayerTurn, IP_BattleStart_UIOnBefore, IP_Dead, IP_HPChange, IP_TurnEndButtonEnemy
    {
        //进入第六阶段检测
        public bool LastPhaseCheck()
        {
            if (this.Last_Phase == null)
            {
                this.Last_Phase = (this.BChar.BuffReturn("B_Kaguya_S_6", false) as B_Kaguya_S_6);
            }
            return this.Last_Phase != null;
        }
        public override void Init()
        {
            base.Init();
            this.LastPhaseCheck();
            this.OnePassive = true;
        }
        //根据难题进度更改描述
        public override string DescExtended()
        {
            string text = base.DescExtended();
            List<string> list = new List<string>
            {
                this.Phase.ToString(),
                ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/Phase_" + Phase),
                ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("Buff/B_Kaguya_P/S_Kaguya_" + Phase + "_S")
            };
            text = text?.Replace("&a", list[0]).Replace("&b", list[1]).Replace("&c", list[2]);
            //switch (this.Phase)
            //{
            //    case 1:
            //        text = text.Replace("&a", "1").Replace("&b", "神宝「耀眼的龙玉」").Replace("&c", "每个阶段开始时，将一张难题「龙颈之玉　-五色的弹丸-」置入手牌中；每个回合开始时，如果手牌中没有难题「龙颈之玉　-五色的弹丸-」，置入手中一张。");
            //        break;
            //    case 2:
            //        text = text.Replace("&a", "2").Replace("&b", "神宝「佛体的金刚石」").Replace("&c", "每个阶段开始时，将一张难题「佛御石之钵　-不碎的意志-」置入手牌中；每个回合开始时，如果手牌中没有难题「佛御石之钵　-不碎的意志-」，置入手中一张。");
            //        break;
            //    case 3:
            //        text = text.Replace("&a", "3").Replace("&b", "神宝「火蜥蜴之盾」").Replace("&c", "每个阶段开始时，将一张难题「火鼠的皮衣　-不焦躁的内心-」置入手牌中；每个回合开始时，如果手牌中没有难题「火鼠的皮衣　-不焦躁的内心-」，置入手中一张。");
            //        break;
            //    case 4:
            //        text = text.Replace("&a", "4").Replace("&b", "神宝「无限的生命之泉」").Replace("&c", "每个阶段开始时，将一张难题「燕的子安贝　-永命线-」置入手牌中；每个回合开始时，如果手牌中没有难题「燕的子安贝　-永命线-」，置入手中一张。");
            //        break;
            //    case 5:
            //        text = text.Replace("&a", "5").Replace("&b", "神宝「蓬莱的玉枝　-梦色之乡-」").Replace("&c", "每个阶段开始时，将一张难题「蓬莱的弹枝　-七色的弹幕-」置入手牌中；每个回合开始时，如果手牌中没有难题「蓬莱的弹枝　-七色的弹幕-」，置入手中一张。");
            //        break;
            //    case 6:
            //        text = text.Replace("&a", "6").Replace("&b", "「永夜归返」").Replace("&c", " ");
            //        break;
            //}
            return text;
        }
        //六阶段前血量降到1时触发转阶段
        public void HPChange(BattleChar Char, bool Healed)
        {
            if (this.Phase < 6 && this.BChar.HP <= 1 && !this.PhaseEnd)
            {
                this.PhaseEnd = true;
                if (this.Phase < 5)
                {
                    Skill skill = Skill.TempSkill("S_Kaguya_ChangePhase", BattleSystem.instance.AllyTeam.LucyAlly, BattleSystem.instance.AllyTeam);
                    skill.isExcept = true;
                    skill.AutoDelete = 1;
                    BattleSystem.instance.AllyTeam.Add(skill, true);
                }
            }
        }
        //检测六阶段额外奖励数量
        public void TurnEndButtonEnemy()
        {
            List<BattleChar> Alive = new List<BattleChar>();
            int num = 0;
            foreach (BattleChar Char in BattleSystem.instance.AllyTeam.Chars)
            {
                if (Char.IsDead == false && Char.BuffFind("B_Kaguya_S_6_0", false) == false)
                {
                    //Debug.Log("找到存活角色");
                    Alive.Add(Char);
                }
                num++;
            }
            this.isDead = Alive.Count < num;
            //Debug.Log(Alive.Count);
            //Debug.Log(num);

        }
        //检测难题整体完成进度，并转阶段
        public void TurnEnd()
        {
            Debug.Log(this.Achieve);
            foreach (CastingSkill castSkill in BattleSystem.instance?.CastSkills)
            {
                if (castSkill.Usestate == BChar)
                {
                    BattleSystem.instance?.CastSkills.Remove(castSkill);
                }
            }
            new WaitForSecondsRealtime(1f);
            if (this.Phase > 0 && this.Phase < 5)
            {
                if (this.PhaseEnd)
                {
                    this.PhaseEnd = true;
                    if (EX_ability_Mokou.ChackConundrum(this.BChar))
                    {
                        this.Achieve += 1;
                        BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd("B_Kaguya_Lucy_" + Phase, this.BChar, false, 0, false, -1, false);
                        Achievement[Phase - 1] = 1;
                        //foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
                        //{
                        //    battleChar.BuffAdd("B_Kaguya_S_Achieve", this.BChar, false, 0, false, -1, false);
                        //}
                    }
                    else
                    {
                        this.BChar.BuffAdd("B_Kaguya_S_Fail", this.BChar, false, 0, false, -1, false);
                    }
                    EX_ability_Mokou.CleanConundrum(this.BChar);
                    if (this.Phase == 4)
                    {
                        this.BChar.BuffAdd("B_Kaguya_S_5", this.BChar, false, 0, false, -1, false);
                    }
                    this.BChar.ParticleOut(Skill.TempSkill("SP_Kaguya_ChangePhase", this.BChar, this.BChar.MyTeam), this.BChar);
                    this.BChar.BuffAdd("B_Kaguya_P_1", this.BChar, false, 0, false, -1, false);
                    new WaitForSecondsRealtime(1f);
                    return;
                }
            }
            else if (this.Phase == 5) 
            {
                if (this.isDead == true && !this.MokouMode)
                {
                    if (this.PhaseEnd)
                    {
                        BattleSystem.DelayInput(this.NormalEnding());
                        new WaitForSecondsRealtime(1f);
                        return;
                    }
                }
                if (this.isDead == false || this.MokouMode)
                {
                    if (this.PhaseEnd)
                    {
                        if (EX_ability_Mokou.ChackConundrum(this.BChar))
                        {
                            this.Achieve += 1;
                            BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd("B_Kaguya_Lucy_" + Phase, this.BChar, false, 0, false, -1, false);
                            Achievement[Phase - 1] = 1;
                        }
                        else
                        {
                            this.BChar.BuffAdd("B_Kaguya_S_Fail", this.BChar, false, 0, false, -1, false);
                        }
                        EX_ability_Mokou.CleanConundrum(this.BChar);
                        this.BChar.ParticleOut(Skill.TempSkill("SP_Kaguya_ChangePhase", this.BChar, this.BChar.MyTeam), this.BChar);
                        this.BChar.BuffRemove("B_Kaguya_P_1", true);
                        this.BChar.BuffRemove("B_Kaguya_S_5", true);
                        BattleSystem.DelayInput(this.Phase6_Start());
                        new WaitForSecondsRealtime(1f);
                        return;
                    }
                }
            }
            else if (this.Phase == 6)
            {
                this.LastPhaseCheck();
                BattleSystem.DelayInput(this.Speak());
                if (Last_Phase.turn_count == 5)
                {
                    BattleSystem.DelayInput(this.GoodEnding());
                }
            }
        }
        //一到五阶段有人死亡，进入一般结局
        public IEnumerator NormalEnding()
        {
            if (Mokou_isTeam && !ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Kaguya_Speak").Value)
            {
                yield return BattleText.InstBattleText_Co(this.BChar,
                  ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Normal1"), true, 0, 0f, true);
                yield return BattleText.InstBattleText_Co(this.BChar,
                  ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Normal2"), true, 0, 0f, true);
                yield return BattleText.InstBattleText_Co(this.BChar,
                  ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Normal3"), true, 0, 0f, true);
            }
            else
            {
                yield return BattleText.InstBattleText_Co(this.BChar, 
                  ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Normal1"), true, 0, 0f, true);
                yield return BattleText.InstBattleText_Co(this.BChar,
                  ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Normal2"), true, 0, 0f, true);
                yield return BattleText.InstBattleText_Co(this.BChar,
                  ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Normal3"), true, 0, 0f, true);
            }
            BattleSystem.DelayInput(this.Dead_Final());
            //this.BChar.Dead(false,false);
            yield break;
        }
        //一到五阶段无人死亡，进入六阶段
        public IEnumerator Phase6_Start()
        {
            if (Mokou_isTeam && !ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Kaguya_Speak").Value)
            {
                yield return BattleText.InstBattleText_Co(this.BChar,
                  ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Phase6_1"), true, 0, 0f, true);
                yield return BattleText.InstBattleText_Co(this.BChar,
                  ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Phase6_2"), true, 0, 0f, true);
            }
            else
            {
                yield return BattleText.InstBattleText_Co(this.BChar,
                  ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Phase6_1"), true, 0, 0f, true);
                yield return BattleText.InstBattleText_Co(this.BChar,
                  ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Phase6_2"), true, 0, 0f, true);
            }
            //Debug.Log("终符1");
            MasterAudio.StopBus("BGM");
            MasterAudio.StopBus("BattleBGM");
            if (ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Kaguya_Music").Value)
            {
                MasterAudio.PlaySound("BGM_Kaguya_End_Vocal", 1f, null, 0f, null, null, false, false);
            }
            else
            {
                MasterAudio.PlaySound("BGM_Kaguya_End", 1f, null, 0f, null, null, false, false);
            }
            this.BChar.BuffAdd("B_Kaguya_S_6", this.BChar, false, 0, false, -1, false);
            yield break;
        }
        //六阶段每回合开始说话
        public IEnumerator Speak()
        {
            yield return new WaitForSecondsRealtime(0.2f);
            if (!ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Kaguya_Speak").Value)
            {
                switch (Last_Phase.turn_count)
                {
                    case 1:
                        //Debug.Log("终符2");
                        yield return BattleText.InstBattleText_Co(this.BChar, 
                          ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Phase6_3"), true, 0, 0f, true);
                        break;
                    case 2:
                        //Debug.Log("终符3");
                        yield return BattleText.InstBattleText_Co(this.BChar,
                          ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Phase6_4"), true, 0, 0f, true);
                        break;
                    case 3:
                        //Debug.Log("终符4");
                        yield return BattleText.InstBattleText_Co(this.BChar,
                          ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Phase6_5"), true, 0, 0f, true);
                        break;
                    case 4:
                        //Debug.Log("终符5");
                        yield return BattleText.InstBattleText_Co(this.BChar,
                          ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Phase6_6"), true, 0, 0f, true);
                        break;
                    default:
                        break;
                }
            }
            yield break;
        }
        //六阶段结束时说话
        public IEnumerator GoodEnding()
        {
            //Debug.Log("终符5- 结束对话");
            yield return new WaitForSecondsRealtime(0.2f);
            if (!ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Kaguya_Speak").Value)
            {
                yield return BattleText.InstBattleText_Co(this.BChar,
                  ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Good1"), true, 0, 0f, true);
                yield return BattleText.InstBattleText_Co(this.BChar,
                  ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Good2"), true, 0, 0f, true);
                //yield return BattleText.InstBattleText_Co(this.BChar,
                //  ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Good3"), true, 0, 0f);
                if (ModManager.IsModEnabled("Eirin"))
                {
                    yield return new WaitForSecondsRealtime(0.2f);
                    foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
                    {
                        if (battleAlly.Info.KeyData == "Eirin")
                        {
                            yield return BattleText.InstBattleTextAlly_Co(battleAlly,
                              ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/EirinDia/Good1"), false);
                        }
                    }
                }
            }
            yield return new WaitForSecondsRealtime(0.2f);
            BattleSystem.DelayInput(this.Dead_Final());
            yield break;
        }
        //如果为妹红单挑，复活友军并移除不死鸟之尾
        public IEnumerator Dead_Final()
        {
            yield return new WaitForSecondsRealtime(0.1f);
            if (MokouMode)
            {
                foreach (Character character in this.list.Keys)
                {
                    character.Equip.Remove(this.list[character]);
                }
                this.list.Clear();
                //foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
                //{
                //    if (battleAlly.Info.KeyData == "Mokou")
                //    {
                //        battleAlly.Info.Equip[this.BChar.Info.Equip.Count - 1] = null;
                //        battleAlly.Info.Equip.RemoveAt(this.BChar.Info.Equip.Count - 1);
                //    }
                //}
            }
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.Chars)
            {
                //Debug.Log("复活开始时击杀的角色");
                if (battleChar.IsDead)
                {
                    battleChar.IsDead = false;
                }
                battleChar.Recovery = battleChar.Info.get_stat.maxhp;
                battleChar.HP = battleChar.Info.get_stat.maxhp;
                if ((battleChar as BattleAlly).UI.gameObject.activeSelf == false)
                {
                    (battleChar as BattleAlly).UI.gameObject.SetActive(true);
                }
            }
            if (SaveManager.NowData.statistics.GetCharData("Mokou").FriendshipLV >= 3 && !MokouSaveManager.instance.Kaguya_Dia)
            {
                MasterAudio.StopBus("BGM");
                MasterAudio.StopBus("BattleBGM");
                MasterAudio.StopBus("SE");
                bool soundFade = false;
                Dialogue MainDialogue = null;
                string MainDialoguePath = ModManager.getModInfo("Mokou").assetInfo.ObjectFromAsset<DialogueTree>("mokouunityassetbundle", "Assets/ModAssets/ModDialogues/FS_Mokou_BambooForest_After.asset");
                DialogueTree MainDialogueTree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(MainDialoguePath, AddressableLoadManager.ManageType.EachStage);
                //Debug.Log(MainDialogueTree != null);
                if (MainDialogueTree != null)
                {
                    MainDialogue = SaveManager.DialoguePlay(MainDialogueTree);
                    MainDialogue.DialogueEnd.RemoveAllListeners();
                    MainDialogue.DialogueEnd.AddListener(delegate ()
                    {
                        PlayData.IsSkip = false;
                        MokouSaveManager.instance.KaguyaDia_Save();
                        soundFade = true;
                        //SaveManager.FriendShipItemAdd("");
                        //this.BattleStart1();
                        //UnityEngine.Object.Destroy(MainDialogue.gameObject);
                    });
                }
                yield return new WaitUntil(() => soundFade);
            }
            yield return new WaitForSecondsRealtime(0.1f);
            this.BChar.Dead(false, true);
            yield break;
        }
        //战斗开始判断妹红在不在队伍中
        public void BattleStartUIOnBefore(BattleSystem Ins)
        {
            if (BattleSystem.instance.GetBattleValue<BV_Kaguya_EX>() == null)
            {
                //Debug.Log("新建BV");
                BattleSystem.instance.BattleValues.Add(new BV_Kaguya_EX());
            }
            Mokou_isTeam = false;
            MasterAudio.StopBus("BGM");
            foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
            {
                if (battleAlly.Info.KeyData == "Mokou")
                {
                    Mokou_isTeam = true;
                }
            }
            BattleSystem.DelayInput(this.Start1());
            this.BChar.BuffAdd("B_Kaguya_Trace", this.BChar, false, 0, false, -1, false);
        }
        //战斗开始的难度选择与对话
        public IEnumerator Start1()
        {
            List<Skill> skills = new List<Skill>
            {
                Skill.TempSkill("S_Kaguya_Difficulty_0", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam),
                Skill.TempSkill("S_Kaguya_Difficulty_1", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam),
            };
            if (Mokou_isTeam)
            {
                skills.Add(Skill.TempSkill("S_Kaguya_Difficulty_2", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam));
                foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
                {
                    if (battleAlly.Info.KeyData == "Mokou" && !ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Kaguya_Speak").Value)
                    {
                        yield return BattleText.InstBattleText_Co(this.BChar,
                          ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Start1"), true, 0, 0f, true);
                        yield return BattleText.InstBattleTextAlly_Co(battleAlly,
                          ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Start2"), false);
                        yield return BattleText.InstBattleText_Co(this.BChar,
                          ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Start3"), true, 0, 0f, true);
                        yield return BattleText.InstBattleTextAlly_Co(battleAlly,
                          ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/MokouMode/Start4"), false);
                        break;
                    }
                }
            }
            else if (ModManager.IsModEnabled("HouraisanKaguya") && PlayData.TSavedata.Party.Find((Character a) => a.KeyData == "HouraisanKaguya") != null)
            {
                if (!ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Kaguya_Speak").Value)
                {
                    foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
                    {
                        if (battleAlly.Info.KeyData == "HouraisanKaguya")
                        {
                            yield return BattleText.InstBattleText_Co(this.BChar,
                              ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/KaguyaDia/Start1"), true, 0, 0f, true);
                            yield return BattleText.InstBattleTextAlly_Co(battleAlly,
                              ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/KaguyaDia/Start2"), false);
                            yield return BattleText.InstBattleTextAlly_Co(battleAlly,
                              ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/KaguyaDia/Start3"), false);
                            yield return BattleText.InstBattleText_Co(this.BChar,
                              ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/KaguyaDia/Start4"), true, 0, 0f, true);
                            yield return BattleText.InstBattleText_Co(this.BChar,
                              ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/KaguyaDia/Start5"), true, 0, 0f, true);
                            yield return BattleText.InstBattleTextAlly_Co(battleAlly,
                              ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/KaguyaDia/Start6"), false);
                        }
                    }
                }
            }
            else if (ModManager.IsModEnabled("Eirin") && PlayData.TSavedata.Party.Find((Character a) => a.KeyData == "Eirin") != null)
            {
                if (!ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Kaguya_Speak").Value)
                {
                    foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
                    {
                        if (battleAlly.Info.KeyData == "Eirin")
                        {
                            yield return BattleText.InstBattleText_Co(this.BChar,
                              ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/EirinDia/Start1"), true, 0, 0f, true);
                            yield return BattleText.InstBattleText_Co(this.BChar,
                              ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/EirinDia/Start2"), true, 0, 0f, true);
                            yield return BattleText.InstBattleTextAlly_Co(battleAlly,
                              ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/EirinDia/Start3"), false);
                            yield return BattleText.InstBattleTextAlly_Co(battleAlly,
                              ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/EirinDia/Start4"), false);
                            yield return BattleText.InstBattleText_Co(this.BChar,
                              ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/EirinDia/Start5"), true, 0, 0f, true);
                            yield return BattleText.InstBattleTextAlly_Co(battleAlly,
                              ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/EirinDia/Start6"), false);
                            yield return BattleText.InstBattleTextAlly_Co(battleAlly,
                              ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/EirinDia/Start7"), false);
                        }
                    }
                }
            }
            else
            {
                if (!ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Kaguya_Speak").Value)
                {
                    yield return BattleText.InstBattleText_Co(this.BChar, 
                      ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start1"), true, 0, 0f, true);
                    yield return BattleText.InstBattleText_Co(this.BChar,
                      ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start2"), true, 0, 0f, true);
                    yield return BattleText.InstBattleText_Co(this.BChar,
                      ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start3"), true, 0, 0f, true);
                    yield return BattleText.InstBattleText_Co(this.BChar,
                      ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start4"), true, 0, 0f, true);
                }
            }
            if (DebugMode)
            {
                skills.Add(Skill.TempSkill("S_Kaguya_Difficulty_Debug", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam));
            }
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skills, new SkillButton.SkillClickDel(this.Del),
              ModManager.getModInfo("Mokou").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Choose1"), false, false, false, false, false));
            yield break;
        }
        //判断选择的难度
        public void Del(SkillButton Mybutton)
        {
            if (Mybutton.Myskill.MySkill.KeyID == "S_Kaguya_Difficulty_0")
            {
                BattleSystem.DelayInput(this.ChooseToFight());
            }
            else if (Mybutton.Myskill.MySkill.KeyID == "S_Kaguya_Difficulty_1")
            {
                BattleSystem.DelayInput(this.ChooseToLunatic());
            }
            else if (Mybutton.Myskill.MySkill.KeyID == "S_Kaguya_Difficulty_2")
            {
                BattleSystem.DelayInput(this.ChooseToMokou());
            }
            else if (Mybutton.Myskill.MySkill.KeyID == "S_Kaguya_Difficulty_Debug")
            {
                BattleSystem.DelayInput(this.Dead_Final());
            }
        }
        //死亡后添加奖励
        public void Dead()
        {
            if (this.Achieve >= 5)
            {
                BattleSystem.instance.Reward.Add(ItemBase.GetItem(new GDESkillData("S_Kaguya_LucyRare")));
            }
            if (this.Phase < 6)
            {
                BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_RedHammer));
                //BattleSystem.instance.Reward.Clear();
            }
            else
            {
                if (LunaticMode)
                {
                    switch (Last_Phase.turn_complete)
                    {
                        case 0:
                            //BattleSystem.instance.Reward.Clear();
                            break;
                        case 1:
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_RedHammer));
                            break;
                        case 2:
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_RedHammer));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookInfinity));
                            break;
                        case 3:
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_RedHammer));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookInfinity));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem("Mokou_Legacy"));
                            break;
                        case 4:
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_RedHammer));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookInfinity));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem("Mokou_Legacy"));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_GoldenBread));
                            break;
                        case 5:
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_RedHammer));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookInfinity));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem("Mokou_Legacy"));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_GoldenBread));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter_Rare));
                            break;
                        default:
                            //BattleSystem.instance.Reward.Clear();
                            break;
                    }
                }
                else
                {
                    switch (Last_Phase.turn_complete)
                    {
                        case 0:
                            //BattleSystem.instance.Reward.Clear();
                            break;
                        case 1:
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread));
                            break;
                        case 2:
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Herb));
                            break;
                        case 3:
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Herb));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter));
                            break;
                        case 4:
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Herb));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem("Mokou_Legacy"));
                            break;
                        case 5:
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Herb));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem("Mokou_Legacy"));
                            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_GoldenBread));
                            break;
                        default:
                            //BattleSystem.instance.Reward.Clear();
                            break;
                    }
                }
            }
        }
        //回合开始获得两次等待机会，并进行6阶段相关判断
        public void Turn()
        {
            this.LastPhaseCheck();
            BattleSystem.instance.AllyTeam.WaitCount++;
            BattleSystem.instance.AllyTeam.WaitCount++;
            if (this.Phase < 6)
            {
                BattleSystem.DelayInput(this.ConundrumAdd());
            }
            if (this.Phase == 6)
            {
                if (this.LastPhaseCheck() && Achievement[Last_Phase.turn_count] == 1)
                {
                    BattleSystem.DelayInput(this.ConundrumAdd1());
                }
            }
        }
        //一到五阶段的难题置入手中
        public IEnumerator ConundrumAdd()
        {
            yield return new WaitForFixedUpdate();
            yield return BattleSystem.instance.ActAfter();
            yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.AllyTeam._Add
              (Skill.TempSkill("S_Kaguya_" + Phase + "_S", BattleSystem.instance.AllyTeam.LucyAlly, BattleSystem.instance.AllyTeam), true, 0));
            yield return null;
            yield break;
        }
        //六阶段特殊露西卡的置入手中
        public IEnumerator ConundrumAdd1()
        {
            yield return new WaitForFixedUpdate();
            yield return BattleSystem.instance.ActAfter();
            BattleSystem.instance.AllyTeam.Add(Skill.TempSkill("S_Kaguya_Lucy_" + 
                Last_Phase.turn_count, BattleSystem.instance.AllyTeam.LucyAlly, BattleSystem.instance.AllyTeam), true);
            yield return null;
            yield break;
        }
        //难度选择妹红单挑
        public IEnumerator ChooseToMokou()
        {
            this.MokouMode = true;
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (battleChar.Info.KeyData == "Mokou")
                {
                    battleChar.BuffAdd("B_Kaguya_MokouMode", battleChar, false, 0, false, -1, false);
                    Item_Equip item_Equip = (Item_Equip)ItemBase.GetItem("Mokou_Plume");
                    battleChar.Info.Equip.Add(item_Equip);
                    this.list.Add(battleChar.Info, item_Equip);
                }
                else
                {
                    (battleChar as BattleAlly).ForceDead();
                    (battleChar as BattleAlly).UI.gameObject.SetActive(false);
                }
            }
            BattleSystem.DelayInput(this.ChooseToLunatic());
            yield return null;
            yield break;
        }
        //难度选择Lunatic
        public IEnumerator ChooseToLunatic()
        {
            this.LunaticMode = true;
            this.BChar.BuffAdd("B_Kaguya_Lunatic", this.BChar, false, 0, false, -1, false);
            BattleSystem.DelayInput(this.ChooseToFight());
            yield return null;
            yield break;
        }
        //难度选择Normal
        public IEnumerator ChooseToFight()
        {
            this.BChar.BuffAdd("B_Kaguya_P_0", this.BChar, false, 0, false, -1, false);
            this.BChar.BuffAdd("B_Kaguya_P_1", this.BChar, false, 0, false, -1, false);
            if (MokouMode)
            {
                MasterAudio.SetBusVolumeByName("BGM", 1f);
                PlaySoundResult PSR = MasterAudio.PlaySound("BGM_Kaguya_MokouMode", 0.8f, null, 0f, null, null, false, false);
            }
            else if (ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Kaguya_Music").Value)
            {
                MasterAudio.SetBusVolumeByName("BGM", 1f);
                PlaySoundResult PSR = MasterAudio.PlaySound("BGM_Kaguya_Vocal", 0.8f, null, 0f, null, null, false, false);
            }
            else
            {
                MasterAudio.SetBusVolumeByName("BGM", 1f);
                PlaySoundResult PSR = MasterAudio.PlaySound("BGM_Kaguya", 0.8f, null, 0f, null, null, false, false);
            }
            yield break;
        }
        //循环BGM播放
        public void BGMLoop()
        {
            if (ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Kaguya_Music").Value)
            {
                PlaySoundResult playSoundResult = new PlaySoundResult();
                playSoundResult = MasterAudio.PlaySound("BGM_Kaguya_Vocal", 0.8f, null, 0f, null, null, false, false);
                playSoundResult.ActingVariation.SoundFinished += this.BGMLoop;
            }
            else
            {
                PlaySoundResult playSoundResult = new PlaySoundResult();
                playSoundResult = MasterAudio.PlaySound("BGM_Kaguya", 0.8f, null, 0f, null, null, false, false);
                playSoundResult.ActingVariation.SoundFinished += this.BGMLoop;
            }
        }
        private Dictionary<Character, Item_Equip> list = new Dictionary<Character, Item_Equip>();
        public List<int> Achievement = new List<int>() { 0, 0, 0, 0, 0, 0};
        public bool isDead;
        public bool LunaticMode = false;
        public bool MokouMode = false;
        public bool DebugMode = false;
        public int Phase = 1;
        public int Achieve;
        public bool PhaseEnd = false;
        public bool Mokou_isTeam = false;
        public B_Kaguya_S_6 Last_Phase;
    }
}