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
using static System.Net.Mime.MediaTypeNames;
using ChronoArkMod.ModData.Settings;
namespace Mokou
{
	/// <summary>
	/// 藤原妹红
	/// Passive:
	/// 每次体力低于0受到致命伤害时,无效此伤害,清除自身所有DEBUFF并提升全属性,然后恢复全部生命值,一场战斗最多生效等级除以2（向上取整）的次数.
	/// </summary>
    public class P_Mokou:Passive_Char, IP_BattleStart_Ones, IP_Hit, IP_Dead, IP_BattleEnd, IP_DamageTake//, IP_DamageTakeFinalOnlyHP
    {
        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (Dmg > 0)
            {
                this.BChar.BuffAdd("B_Mokou_T_1", this.BChar, false, 0, false, -1, false);
            }
        }
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }
        public int checkCount = 0;
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            checkCount += 1;
            if (checkCount >= 12)
            {
                checkCount = 0;
                if (this.BChar.BuffFind("B_Mokou_0", false))
                {
                    this.Mokou_Rebirth = this.BChar.BuffReturn("B_Mokou_0", false).StackNum;
                }
                else
                {
                    this.Mokou_Rebirth = 0;
                }
                if (this.BChar.BuffFind("B_Mokou_0", false))
                {
                    this.Mokou_Rebirth_times_Ex = this.BChar.BuffReturn("B_Mokou_0", false).BuffData.MaxStack;
                }
                else
                {
                    this.Mokou_Rebirth_times_Ex = this.Mokou_Rebirth_times;
                }
            }
        }
        public void BattleStart(BattleSystem Ins)
        {
            int num = 0;
            this.battleEnd = false;
            this.Mokou_Rebirth = 0;
            if (this.BChar.BuffFind("B_Kaguya_MokouMode", false))
            {
                this.Mokou_Rebirth_times = 4;
            }
            else
            {
                this.Mokou_Rebirth_times = (this.BChar.Info.LV + 1) / 2;
            }
            this.Mokou_First_3rd = true;
            foreach (BattleChar Char in BattleSystem.instance.AllyList)
            {
                if(Char.Info.KeyData == "Mokou")
                {
                    num++;
                }
            }
            if (num > 1)
            {
                Mokou_First_3rd = false;
            }
        }
        //public void DamakeTakeFinal(BattleChar User, int Dmg, bool Cri, bool Pain, ref bool resist)
        //{
        //    if (this.Mokou_Rebirth < this.Mokou_Rebirth_times && this.BChar.Info.Hp <= 0)
        //    {
        //        resist = true;
        //        if (this.Mokou_Rebirth == this.Mokou_Rebirth_times - 1 && Mokou_First_3rd == true)
        //        {
        //            BattleSystem.DelayInput(this.Angry());
        //            Mokou_First_3rd = false;
        //            //new WaitForSecondsRealtime(4.5f);
        //            EX_ability_Mokou.MokouRebirth(this.BChar, false);
        //        }
        //        else
        //        {
        //            EX_ability_Mokou.MokouRebirth(this.BChar, true);
        //        }
        //    }
        //}

        public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false,
          bool NOEFFECT = false, BattleChar Target = null)
        {
            if (this.Mokou_Rebirth < this.Mokou_Rebirth_times_Ex && this.BChar.Info.Hp <= 0)
            {
                resist = true;
                if (this.Mokou_Rebirth == this.Mokou_Rebirth_times_Ex - 1 && Mokou_First_3rd == true)
                {
                    //BattleSystem.DelayInput(this.Angry());
                    //Mokou_First_3rd = false;
                    EX_ability_Mokou.MokouRebirth(this.BChar, false);
                }
                else
                {
                    EX_ability_Mokou.MokouRebirth(this.BChar, true);
                }
            }
        }
        //public IEnumerator Angry()
        //{
        //    MasterAudio.FadeBusToVolume("BGM", 0f, 0.5f, null, false, false);
        //    MasterAudio.FadeBusToVolume("BattleBGM", 0f, 0.5f, null, false, false);
        //    MasterAudio.PlaySound("Mokou_angry", 2f, null, 0f, null, null, false, false);
        //    yield return BattleText.InstBattleTextAlly_Co(this.BChar, "你们惹老子生气了", false);
        //    yield return BattleText.InstBattleTextAlly_Co(this.BChar, "做好觉悟吧！", false);
        //    bossBattle = BattleSystem.instance.BossBattle;
        //    if (bossBattle)
        //    {
        //        MasterAudio.FadeBusToVolume("BattleBGM", 1f, 1f, null, false, false);
        //        PlaySoundResult PSR = MasterAudio.PlaySound("BattleBGM_Mokou_Angry", 1f, null, 0f, null, null, false, false);
        //        if (ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Mokou_Music_Loop").Value)
        //        {
        //            PSR.ActingVariation.SoundFinished += this.BGMLoop;
        //        }
        //        else
        //        {
        //            PSR.ActingVariation.SoundFinished += this.BGMEnd;
        //        }
        //    }
        //    else
        //    {
        //        MasterAudio.FadeBusToVolume("BGM", 1f, 1f, null, false, false);
        //        PlaySoundResult PSR = MasterAudio.PlaySound("BGM_Mokou_Angry", 1f, null, 0f, null, null, false, false);
        //        if (ModManager.getModInfo("Mokou").GetSetting<ToggleSetting>("Mokou_Music_Loop").Value)
        //        {
        //            PSR.ActingVariation.SoundFinished += this.BGMLoop;
        //        }
        //        else
        //        {
        //            PSR.ActingVariation.SoundFinished += this.BGMEnd;
        //        }
        //    }
        //    yield return new WaitForSecondsRealtime(0.1f);
        //    yield break;
        //}
        public void BattleEnd()
        {
            this.battleEnd = true;
            if (Mokou_First_3rd == false)
            {
                EX_ability_Mokou.BGMEnd();
            }
        }
        //public void BGMEnd()
        //{
        //    if (bossBattle)
        //    {
        //        MasterAudio.StopBus("BattleBGM");
        //        MasterAudio.FadeBusToVolume("BGM", 1f, 1f, null, false, false);
        //        MasterAudio.FadeBusToVolume("BattleBGM", 0f, 0.5f, null, false, false);
        //    }
        //    else
        //    {
        //        MasterAudio.StopBus("BGM");
        //        MasterAudio.FadeBusToVolume("BGM", 0f, 0.5f, null, false, false);
        //        MasterAudio.FadeBusToVolume("BattleBGM", 1f, 1f, null, false, false);
        //    }
        //}
        public void Dead()
        {
            MasterAudio.PlaySound("Mokou_Dead", 2f, null, 0f, null, null, false, false);
            EX_ability_Mokou.BGMEnd();
        }
        //public void BGMLoop()
        //{
        //    if (!battleEnd)
        //    {
        //        if (bossBattle)
        //        {
        //            PlaySoundResult playSoundResult = new PlaySoundResult();
        //            playSoundResult = MasterAudio.PlaySound("BattleBGM_Mokou_Angry", 0.8f, null, 0f, null, null, false, false);
        //            playSoundResult.ActingVariation.SoundFinished += this.BGMLoop;
        //        }
        //        else
        //        {
        //            PlaySoundResult playSoundResult = new PlaySoundResult();
        //            playSoundResult = MasterAudio.PlaySound("BGM_Mokou_Angry", 0.8f, null, 0f, null, null, false, false);
        //            playSoundResult.ActingVariation.SoundFinished += this.BGMLoop;
        //        }
        //    }
        //}
        public bool battleEnd = false;
        public bool bossBattle = false;
        public int Mokou_Rebirth = 0;
        public int Mokou_Rebirth_times = 0;
        public int Mokou_Rebirth_times_Ex = 0;
        public bool Mokou_First_3rd = true;
    }
}