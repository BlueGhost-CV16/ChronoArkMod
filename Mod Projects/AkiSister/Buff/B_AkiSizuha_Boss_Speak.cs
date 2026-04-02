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
using System.Xml.Serialization;
namespace AkiSister
{
    public class B_AkiSizuha_Boss_Speak : Buff, IP_BattleStart_UIOnBefore//, IP_SomeOneDead
    {
        public static string AkiSisterLanguage(string text)
        {
            return ModManager.getModInfo("AkiSister").localizationInfo.SystemLocalizationUpdate(text);
        }
        public void BattleStartUIOnBefore(BattleSystem Ins)
        {
            MasterAudio.SetBusVolumeByName("BGM", 1f);
            MasterAudio.PlaySound("Aki_Normal", 1f);
            BattleSystem.DelayInput(this.Start1());
        }
        public IEnumerator Start1()
        {
            BattleEnemy AkiSizuha = BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == "Boss_AkiSizuha");
            BattleEnemy AkiMinoriko = BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == "Boss_AkiMinoriko");
            yield return new WaitForSecondsRealtime(0.5f);
            yield return BattleText.InstBattleText_Co(AkiSizuha, AkiSisterLanguage("BattleDia/AkiSister/Normal/Start1"), targetlook: true, NoWaitText: true);
            yield return BattleText.InstBattleText_Co(AkiMinoriko, AkiSisterLanguage("BattleDia/AkiSister/Normal/Start2"), NoWaitText: true);
            yield return BattleText.InstBattleText_Co(AkiSizuha, AkiSisterLanguage("BattleDia/AkiSister/Normal/Start3"), NoWaitText: true);
            //MasterAudio.SetBusVolumeByName("BGM", 1f);
            //MasterAudio.PlaySound("Aki_Normal", 1f);
        }
        //public void SomeOneDead(BattleChar DeadChar)
        //{
        //    if (DeadChar.Info.KeyData == "Boss_AkiMinoriko")
        //    {
        //
        //    }
        //}
    }
}