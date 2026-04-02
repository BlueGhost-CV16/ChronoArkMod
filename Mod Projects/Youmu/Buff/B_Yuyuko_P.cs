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
using Spine;
using System.Drawing;
using System.Security.Cryptography;
using System.ComponentModel;
using Dialogical;
namespace Youmu
{
    /// <summary>
    /// 亡灵公主
    /// 自身体力值第一次低于10时，恢复全部生命值，释放幽蝶「Ghost Spot　- 樱花 -」并切换形态。
    /// 自身体力值第二次低于10时，恢复至10%并释放樱符「完全墨染的樱花 -开花-」。
    /// 当前形态：&a
    /// </summary>
    public class B_Yuyuko_P : Buff, IP_BattleStart_UIOnBefore, IP_HPChange, IP_SomeOneDead, IP_TurnEnd, IP_PlayerTurn, IP_Dead
    {
        //public bool LastPhaseCheck()
        //{
        //    if (this.Last_Phase == null)
        //    {
        //        this.Last_Phase = (this.BChar.BuffReturn("B_Yuyuko_S_6", false) as B_Yuyuko_S_6);
        //    }
        //    return this.Last_Phase != null;
        //}
        public override void Init()
        {
            base.Init();
            //this.LastPhaseCheck();
            this.OnePassive = true;
        }
        public override string DescExtended()
        {
            string text = base.DescExtended();
            string phase = ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("Buff/B_Yuyuko_P/Phase_" + Phase);
            switch(this.Phase)
            {
                case 1:
                    text = text?.Replace("&a", phase).Replace("&b", ((int)(this.BChar.Info.get_stat.reg * 2f)).ToString());
                    break;
                case 2:
                    text = text?.Replace("&a", phase).Replace("&b", ((int)(this.BChar.Info.get_stat.atk * 0.2f)).ToString());
                    break;
            }
            //if (this.Phase == 1)
            //{
            //    text = text?.Replace("&a", phase).Replace("&b", ((int)(this.BChar.Info.get_stat.reg * 2f)).ToString());
            //}
            //else if (this.Phase == 2)
            //{
            //    text = text?.Replace("&a", phase).Replace("&b", ((int)(this.BChar.Info.get_stat.atk * 0.2f)).ToString());
            //}
            text = text?.Replace("&a", phase);
            return text;
        }
        //public void HPChange(BattleChar Char, bool Healed)
        //{
        //    if (this.Phase < 3 && this.BChar.HP < 10)
        //    {
        //        this.BChar.HP = 10;
        //    }
        //}
        public Transform ShiftParticle()
        {
            //Debug.Log("开始寻找敌人object");
            if (BChar is BattleEnemy battleEnemy && (UnityEngine.Object)(object)battleEnemy.MyUIObject.custom != (UnityEngine.Object)null)
            {
                //Debug.Log("找到敌人object");
                Transform transform = ((UnityEngine.Component)battleEnemy.MyUIObject.custom).gameObject.transform;
                //Debug.Log(transform.name);
                //Debug.Log(transform.childCount);
                for (int i = 0; i < transform.childCount; i++)
                {
                    //Debug.Log(((UnityEngine.Object)((Component)transform).transform.GetChild(i)).name);
                    if (((UnityEngine.Object)((UnityEngine.Component)transform).transform.GetChild(i)).name == "Yuyuko_Fan_Particle")
                    {
                        //Debug.Log("找到粒子系统");
                        return ((UnityEngine.Component)transform).transform.GetChild(i);
                    }
                }
            }
            return null;
        }
        public void HPChange(BattleChar Char, bool Healed)
        {
            //喜欢清不可解除是吧
            //if (BattleSystem.instance.TurnNum >= 2)
            //{
            //    foreach (BattleChar battleChar in BattleSystem.instance.AllyList)
            //    {
            //        if (!battleChar.BuffFind("B_Yuyuko_T"))
            //        {
            //            for (int i = 0; i < 5; i++)
            //            {
            //                battleChar.BuffAdd("B_Yuyuko_T", this.BChar);
            //            }
            //        }
            //    }
            //}
            if (UnDead && this.BChar.HP < 10)
            {
                //Debug.Log(this.Phase);
                this.BChar.HP = 10;
                if (!this.PhaseEnd && BattleSystem.instance.TurnNum != 1 && !this.PhaseChange)
                {
                    this.PhaseEnd = true;
                    switch (this.Phase)
                    {
                        case 1:
                            BattleSystem.DelayInputAfter(this.PhaseChange1());
                            //this.BChar.BuffAdd("B_Yuyuko_P_1", this.BChar);
                            break;
                        case 2:
                            BattleSystem.DelayInputAfter(this.PhaseChange2());
                            break;
                    }
                }
            }
        }
        public IEnumerator PhaseChange1()
        {
            Transform val2 = this.ShiftParticle();
            if ((UnityEngine.Object)(object)val2 != (UnityEngine.Object)null)
            {
                ParticleSystem component2 = ((UnityEngine.Component)val2).GetComponent<ParticleSystem>();
                if (component2 != null)
                {
                    Debug.Log("播放粒子系统");
                    ((UnityEngine.Component)val2).gameObject.SetActive(true);
                    component2.Play();
                }
            }
            yield return new WaitForSecondsRealtime(2f);
            Debug.Log("开始切换立绘！");
            (this.BChar as BattleEnemy).ChangeSprite(ModManager.getModInfo("Youmu").
              assetInfo.GetAssetBundle("youmu_dialogue").LoadAsset<GameObject>("Yuyuko_Phase2"));
            yield return new WaitForSecondsRealtime(0.5f);
            if (this.BChar.BuffFind("B_Yuyuko_S_1"))
            {
                this.BChar.BuffRemove("B_Yuyuko_S_1");
            }
            this.BChar.Heal(this.BChar, this.BChar.Info.get_stat.maxhp, false);
            if (this.BChar.HP <= this.BChar.Info.get_stat.maxhp)
            {
                this.BChar.HP = this.BChar.Info.get_stat.maxhp;
            }
            List<BattleChar> list = new List<BattleChar>();
            List<BattleChar> list1 = new List<BattleChar>
            {
                this.BChar
            };
            Skill skill = Skill.TempSkill("S_Yuyuko_6", this.BChar, this.BChar.MyTeam);
            Skill skill1 = Skill.TempSkill("S_Yuyuko_7", this.BChar, this.BChar.MyTeam);
            list.AddRange((this.BChar as BattleEnemy).Ai.TargetSelect(skill));
            BattleSystem.instance.EnemyCastEnqueue(this.BChar as BattleEnemy, skill, list, BattleSystem.instance.AllyTeam.TurnActionNum + 1, false);
            BattleSystem.instance.EnemyCastEnqueue(this.BChar as BattleEnemy, skill1, list1, BattleSystem.instance.AllyTeam.TurnActionNum + 2, false);
            Phase = 2;
            PhaseEnd = false;
            //PhaseChange = false;
            TurnCount = 1;
            yield break;
        }
        public IEnumerator PhaseChange2()
        {
            if (this.BChar.BuffFind("B_Yuyuko_S_6"))
            {
                this.BChar.BuffRemove("B_Yuyuko_S_6");
            }
            this.BChar.Heal(this.BChar, (float)(this.BChar.Info.get_stat.maxhp * 0.15 - this.BChar.HP), false);
            if (this.BChar.HP <= (int)(this.BChar.Info.get_stat.maxhp * 0.15))
            {
                this.BChar.HP = (int)(this.BChar.Info.get_stat.maxhp * 0.15);
            }
            List<BattleChar> list = new List<BattleChar>();
            Skill skill = Skill.TempSkill("S_Yuyuko_11", this.BChar, this.BChar.MyTeam);
            list.AddRange((this.BChar as BattleEnemy).Ai.TargetSelect(skill));
            BattleSystem.instance.EnemyCastEnqueue(this.BChar as BattleEnemy, skill, list, BattleSystem.instance.AllyTeam.TurnActionNum + 1, false);
            UnDead = false;
            PhaseEnd = false;
            //TurnCount = 0;
            yield break;
        }
        public void BattleStartUIOnBefore(BattleSystem Ins)
        {
            Debug.Log("开始切换立绘！");
            (this.BChar as BattleEnemy).ChangeSprite(ModManager.getModInfo("Youmu").
              assetInfo.GetAssetBundle("youmu_dialogue").LoadAsset<GameObject>("Yuyuko_Phase1"));
            Transform val2 = this.ShiftParticle();
            if ((UnityEngine.Object)(object)val2 != (UnityEngine.Object)null)
            {
                ParticleSystem component2 = ((UnityEngine.Component)val2).GetComponent<ParticleSystem>();
                if (component2 != null)
                {
                    //Debug.Log("播放粒子系统");
                    ((UnityEngine.Component)val2).gameObject.SetActive(false);
                    component2.Stop();
                }
            }
            Ins.BattleExtended.Add(new BattleEvent_Yuyuko());
            BattleEvent_Yuyuko.Boss = this.BChar;
            BattleEvent_Yuyuko.MainP = this;
            Youmu_isTeam = false;
            MasterAudio.StopBus("BGM");
            foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
            {
                if (battleAlly.Info.KeyData == "Youmu")
                {
                    Youmu_isTeam = true;
                }
            }
            BattleSystem.DelayInput(this.Start1());
            //this.BChar.BuffAdd("B_Yuyuko_P_0", this.BChar, false, 0, false, -1, false);
        }
        public IEnumerator Start1()
        {
            List<Skill> skills = new List<Skill>
            {
                Skill.TempSkill("S_Yuyuko_Difficulty_0", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam),
                Skill.TempSkill("S_Yuyuko_Difficulty_1", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam),
            };
            if (Youmu_isTeam)
            {
                //skills.Add(Skill.TempSkill("S_Yuyuko_Difficulty_2", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam));
                foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
                {
                    if (battleAlly.Info.KeyData == "Youmu")
                    {
                        yield return BattleText.InstBattleText_Co(this.BChar,
                          ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/YoumuMode/Start1"), true, 0, 0f, true);
                        yield return BattleText.InstBattleTextAlly_Co(battleAlly,
                          ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/YoumuMode/Start2"), false);
                        yield return BattleText.InstBattleText_Co(this.BChar,
                          ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/YoumuMode/Start3"), true, 0, 0f, true);
                        yield return BattleText.InstBattleTextAlly_Co(battleAlly,
                          ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/YoumuMode/Start4"), false);
                    }
                }
            }
            else
            {
                //if (!ModManager.getModInfo("Youmu").GetSetting<ToggleSetting>("Yuyuko_Speak").Value)
                //{
                    yield return BattleText.InstBattleText_Co(this.BChar,
                      ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start1"), true, 0, 0f, true);
                    yield return BattleText.InstBattleText_Co(this.BChar,
                      ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start2"), true, 0, 0f, true);
                    yield return BattleText.InstBattleText_Co(this.BChar,
                      ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start3"), true, 0, 0f, true);
                    yield return BattleText.InstBattleText_Co(this.BChar,
                      ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Start4"), true, 0, 0f, true);
                //}
            }
            //if (DebugMode)
            //{
            //    skills.Add(Skill.TempSkill("S_Yuyuko_Difficulty_Debug", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam));
            //}
            BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skills, new SkillButton.SkillClickDel(this.Del),
              ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/NormalMode/Choose1"), false, false, false, false, false));
            yield break;
        }
        public void Del(SkillButton Mybutton)
        {
            if (Mybutton.Myskill.MySkill.KeyID == "S_Yuyuko_Difficulty_0")
            {
                BattleSystem.DelayInput(this.ChooseToFight());
            }
            else if (Mybutton.Myskill.MySkill.KeyID == "S_Yuyuko_Difficulty_1")
            {
                BattleSystem.DelayInput(this.ChooseToLunatic());
            }
            //else if (Mybutton.Myskill.MySkill.KeyID == "S_Yuyuko_Difficulty_2")
            //{
            //    BattleSystem.DelayInput(this.ChooseToYoumu());
            //}
            //else if (Mybutton.Myskill.MySkill.KeyID == "S_Yuyuko_Difficulty_Debug")
            //{
            //    BattleSystem.DelayInput(this.Dead_Final());
            //}
        }
        public IEnumerator ChooseToLunatic()
        {
            BattleEvent_Yuyuko.LunaticMode = true;
            this.BChar.BuffAdd("B_Yuyuko_Lunatic", this.BChar, false, 0, false, -1, false);
            //yield return new WaitForSecondsRealtime(1f);
            BattleSystem.DelayInput(this.ChooseToFight());
            yield return null;
            yield break;
        }
        public IEnumerator ChooseToFight()
        {
            this.BChar.BuffAdd("B_Yuyuko_P_0", this.BChar, false, 0, false, -1, false);
            BattleSystem.DelayInput(EX_ability_Youmu.CreateNewGhost());
            BattleSystem.DelayInput(EX_ability_Youmu.CreateNewGhost());
            //this.BChar.BuffAdd("B_Yuyuko_P_1", this.BChar, false, 0, false, -1, false);
            //if (Youmu_isTeam)
            //{
            //    MasterAudio.SetBusVolumeByName("BGM", 1f);
            //    PlaySoundResult PSR = MasterAudio.PlaySound("BGM_Yuyuko_YoumuMode", 0.8f, null, 0f, null, null, false, false);
            //}
            //else if (ModManager.getModInfo("Youmu").GetSetting<ToggleSetting>("Yuyuko_Music").Value)
            //{
            //    MasterAudio.SetBusVolumeByName("BGM", 1f);
            //    PlaySoundResult PSR = MasterAudio.PlaySound("BGM_Yuyuko_Vocal", 0.8f, null, 0f, null, null, false, false);
            //}
            //else
            //{
            BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd("B_Yuyuko_NoEnd", this.BChar, false, 0, false, -1, false);
            MasterAudio.SetBusVolumeByName("BGM", 1f);
            MasterAudio.PlaySound("BGM_Yuyuko", 0.8f, null, 0f, null, null, false, false);
            //}
            yield break;
        }
        public void SomeOneDead(BattleChar DeadChar)
        {
            Yuyuko_Position yuyuko_Position = BattleEvent_Yuyuko.occupiedPositions.Find((Yuyuko_Position i) => i.Enemy == DeadChar);
            if (yuyuko_Position != null)
            {
                if (Phase == 1)
                {
                    this.BChar.Heal(this.BChar, this.BChar.Info.get_stat.reg * 2f, this.BChar.GetCri());
                }
                else if (Phase == 2)
                {
                    foreach (BattleAlly battleAlly in BattleSystem.instance.AllyList)
                    {
                        battleAlly.Damage(this.BChar, (int)(this.BChar.Info.get_stat.atk * 0.2f), false, true);
                    }
                }
                Ghost_DeadNum += 1;
            }
        }
        public void TurnEnd()
        {
            //Debug.Log(TurnCount);
            if (Phase == 1 && TurnCount >= 5)
            {
                PhaseChange = true;
                TurnCount = 0;
            }
            else
            {
                PhaseChange = false;
                this.TurnCount += 1;
            }
        }
        [Description("默认情况下，先进行回合开始时点，再进行技能选择时点")]
        public void Turn()
        {
            //Debug.Log(TurnCount);
            //Debug.Log(PhaseChange);
            if (PhaseChange)
            {
                BattleSystem.DelayInputAfter(this.PhaseChange1());
            }
        }
        public void Dead()
        {
            BattleSystem.DelayInput(this.StoryOut());
            //BattleSystem.DelayInputAfter(this.Phase3Start());
        }
        public IEnumerator StoryOut()
        {
            yield return new WaitForFixedUpdate();
            foreach (BattleChar BattleChar in BattleSystem.instance.EnemyList)
            {
                if (BattleChar.Info.KeyData == "Enemy_Yuyuko_Ghost")
                {
                    BattleChar.Dead();
                }
            }
            //for (int i = 10; i > 0; i--)
            //{
            //    MasterAudio.FadeBusToVolume("BGM", i * 0.1f, 40f, null, false, false);
            //    //MasterAudio.FadeBusToVolume("BattleBGM", i * 0.1f, 0.5f, null, false, false);
            //    yield return new WaitForSecondsRealtime(0.4f);
            //}
            MasterAudio.FadeBusToVolume("BGM", 0f, 40f, null, false, false);
            MasterAudio.StopBus("BGM");
            MasterAudio.StopBus("BattleBGM");
            yield return new WaitForSecondsRealtime(0.3f);
            //MasterAudio.PlaySound("BGM_Yuyuko_End", 1f, null, 0f, null, null, false, false);
            Dialogue MainDialogue = null;
            string MainDialoguePath = ModManager.getModInfo("Youmu").assetInfo.ObjectFromAsset<DialogueTree>("youmuunityassetbundle", "Assets/ModAssets/ModDialogues/Youmu_YuyukoDead.asset");
            DialogueTree MainDialogueTree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(MainDialoguePath, AddressableLoadManager.ManageType.EachStage);
            //Debug.Log(MainDialogueTree != null);
            if (MainDialogueTree != null)
            {
                MainDialogue = SaveManager.DialoguePlay(MainDialogueTree);
                //MainDialogue.DialogueEnd.RemoveAllListeners();
                MainDialogue.DialogueEnd.AddListener(delegate ()
                {
                    PlayData.IsSkip = false;
                    BattleSystem.DelayInput(this.Phase3Start());
                    //UnityEngine.Object.Destroy(MainDialogue.gameObject);
                });
            }
            //if ((UnityEngine.Object)(object)UIManager.inst?.MainCanvas != (UnityEngine.Object)null)
            //{
            //    //Transform transform = ((Component)UIManager.inst.MainCanvas).transform;
            //    //float x = (float)(-(Screen.width / 2) + Screen.width * 0.4);
            //    float num = (float)(-(Screen.width / 2) + Screen.width * 0.45);
            //    float num2 = (float)(-(Screen.height / 2) + Screen.height * 0.55);
            //    float num3 = (float)(-(Screen.width / 2) + Screen.width * 0.45);
            //    float num4 = (float)(-(Screen.height / 2) + Screen.height * 0.515);
            //    EffectView.SimpleTextout(new Vector3(num, num2, 0f),
            //      ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/Phase2/Endding1"), true, 1.5f, false, 0f);
            //    yield return new WaitForSecondsRealtime(2f);
            //    EffectView.SimpleTextout(new Vector3(num3, num4, 0f),
            //      ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/Phase2/Endding2"), true, 1.5f, false, 0.15f);
            //}
            //yield return new WaitForSecondsRealtime(3f);
            //EffectView.SimpleTextout(this.BChar.transform,
            //  ModManager.getModInfo("Youmu").localizationInfo.SystemLocalizationUpdate("BattleDia/Phase2/Endding"), 1f, false, 1f);
            yield return null;
        }
        public IEnumerator Phase3Start()
        {
            //yield return new WaitForSecondsRealtime(5f);
            MasterAudio.FadeBusToVolume("BGM", 1f, 1f, null, false, false);
            MasterAudio.FadeBusToVolume("BattleBGM", 0f, 0.5f, null, false, false);
            MasterAudio.PlaySound("BGM_Yuyuko_End", 1f, null, 0f, null, null, false, false);
            BattleChar Tree = BattleSystem.instance.CreatEnemy("Enemy_SaigyouAyakashi", new Vector3(0f, 0f, 1.2f), true, false);
            if (BattleEvent_Yuyuko.LunaticMode)
            {
                Tree?.BuffAdd("B_Yuyuko_Lunatic", BattleSystem.instance.DummyChar, false, 0, false, -1, false);
            }
            //yield return new WaitForFixedUpdate();
            //if (!BattleSystem.instance.NowEndedTurn)
            //{
            //    BattleSystem.DelayInput(BattleSystem.instance.ForceTurnEnd());              
            //}
            yield break;
        }
        public int Phase = 1;
        public int TurnCount = 1;
        public int Ghost_DeadNum = 0;
        public bool UnDead = true;
        public bool PhaseChange = false;
        public bool PhaseEnd = false;
        public bool Youmu_isTeam = false;
        public bool LunaticMode = false;
    }
}