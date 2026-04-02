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
namespace CirnoAndDaiyousei
{
    public class B_Daiyousei_Blue_Speek : Buff, IP_BattleStart_UIOnBefore, IP_Dead
    {
        private static ModLocalizationInfo DaiyouseiInfo = ModManager.getModInfo("CirnoAndDaiyousei").localizationInfo;
        private static string DaiyouseiLanguage(string text)
        {
            return DaiyouseiInfo.SystemLocalizationUpdate(text);
        }
        public void BattleStartUIOnBefore(BattleSystem Ins)
        {
            MasterAudio.StopBus("BGM");
            BattleSystem.DelayInput(this.Start1());
        }
        public IEnumerator Start1()
        {
            BattleEnemy Blue = BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == "Boss_Daiyousei_Blue");
            BattleEnemy Pink = BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == "Boss_Daiyousei_Pink");
            BattleEnemy Daiyousei = BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == "Boss_Daiyousei");
            BattleChar Daiyousei_ally = BattleSystem.instance.AllyList.Find((BattleAlly a) => a.Info.KeyData == "Daiyousei");
            BattleChar Cirno = BattleSystem.instance.AllyList.Find((BattleAlly a) => a.Info.KeyData == "Cirno");
            if (Daiyousei_ally != null)
            {
                yield return new WaitForSecondsRealtime(1f);
                yield return BattleText.InstBattleText_Co(Daiyousei, DaiyouseiLanguage("BattleDia/DaiyouseiHouse/Daiyousei/Start1"), NoWaitText: true);
                Daiyousei.Dead(true, true);
                yield return BattleText.InstBattleText_Co(Blue, DaiyouseiLanguage("BattleDia/DaiyouseiHouse/Daiyousei/Start2"), targetlook: true, NoWaitText: true);
                yield return BattleText.InstBattleText_Co(Pink, DaiyouseiLanguage("BattleDia/DaiyouseiHouse/Daiyousei/Start3"), NoWaitText: true);
                Blue.BuffAdd("B_Daiyousei_Lunatic", Blue);
                Pink.BuffAdd("B_Daiyousei_Lunatic", Pink);
                yield return BattleText.InstBattleTextAlly_Co(Daiyousei_ally, DaiyouseiLanguage("BattleDia/DaiyouseiHouse/Daiyousei/Start4"));

            }
            else if (Cirno != null)
            {
                yield return new WaitForSecondsRealtime(1f);
                yield return BattleText.InstBattleTextAlly_Co(Cirno, DaiyouseiLanguage("BattleDia/DaiyouseiHouse/Cirno/Start1"));
                yield return BattleText.InstBattleText_Co(Daiyousei, DaiyouseiLanguage("BattleDia/DaiyouseiHouse/Cirno/Start2"), NoWaitText: true);
                yield return BattleText.InstBattleText_Co(Blue, DaiyouseiLanguage("BattleDia/DaiyouseiHouse/Cirno/Start3"), targetlook: true, NoWaitText: true);
                yield return BattleText.InstBattleText_Co(Pink, DaiyouseiLanguage("BattleDia/DaiyouseiHouse/Cirno/Start4"), NoWaitText: true);
                yield return BattleText.InstBattleText_Co(Daiyousei, DaiyouseiLanguage("BattleDia/DaiyouseiHouse/Cirno/Start5"), NoWaitText: true);
                Daiyousei.BuffAdd("B_Daiyousei_CirnoSpeek", Daiyousei);
            }
            else
            {
                yield return new WaitForSecondsRealtime(1f);
                yield return BattleText.InstBattleText_Co(Blue, DaiyouseiLanguage("BattleDia/DaiyouseiHouse/Normal/Start1"), targetlook: true, NoWaitText: true);
                yield return BattleText.InstBattleText_Co(Pink, DaiyouseiLanguage("BattleDia/DaiyouseiHouse/Normal/Start2"), NoWaitText: true);
                yield return BattleText.InstBattleText_Co(Daiyousei, DaiyouseiLanguage("BattleDia/DaiyouseiHouse/Normal/Start3"), NoWaitText: true);
                yield return BattleText.InstBattleTextAlly_Co(BattleSystem.instance.AllyList[0], DaiyouseiLanguage("BattleDia/DaiyouseiHouse/Normal/Start4"), false);
                yield return BattleText.InstBattleTextAlly_Co(BattleSystem.instance.AllyList[0], DaiyouseiLanguage("BattleDia/DaiyouseiHouse/Normal/Start5"), false);
                yield return BattleText.InstBattleText_Co(Blue, DaiyouseiLanguage("BattleDia/DaiyouseiHouse/Normal/Start6"), NoWaitText: true);
                yield return BattleText.InstBattleText_Co(Pink, DaiyouseiLanguage("BattleDia/DaiyouseiHouse/Normal/Start7"), NoWaitText: true);
            }
            MasterAudio.SetBusVolumeByName("BGM", 1f);
            MasterAudio.PlaySound("Three Daiyousei", 0.8f);
        }
        public void Dead()
        {
            //BattleSystem.instance.Reward.Clear();
            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key));
            BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, RandomManager.RandomInt(this.BChar.GetRandomClass().Main, 10, 200)));
            if (RandomManager.RandomPer(this.BChar.GetRandomClass().Main, 100, 50))
            {
                BattleSystem.instance.Reward.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Soul, 1));
            }
        }
    }
}