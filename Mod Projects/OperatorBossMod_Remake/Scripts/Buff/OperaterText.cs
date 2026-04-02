using System;
using System.Collections;
using System.Collections.Generic;
using ChronoArkMod;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using UnityEngine;
using UnityEngine.AI;

namespace OperatorBossMod_Remake
{
    public class OperatorText
    {
        public static IEnumerator Text(BattleChar battleChar,string text)
        {
            Vector3 vec = new Vector3();
            bool haschar = true;
            try
            {
                vec = (battleChar as BattleEnemy).MyUIObject.custom.Head.transform.position;
            }
            catch
            {
                haschar = false;
            }
            if (haschar) 
            {
                yield return BattleText.InstBattleText_Co(vec, text);
            }
            yield break;
            
        }
        public static IEnumerator BattleStartText(BattleChar battleChar)
        {
            yield return Text(battleChar, OperatorLanguage("BattleStartText_0"));
            yield return Text(battleChar, OperatorLanguage("BattleStartText_1"));
            yield return Text(battleChar, OperatorLanguage("BattleStartText_2"));
        }
        public static IEnumerator Stack6(BattleChar battleChar)
        {
            yield return Text(battleChar, OperatorLanguage("Stack6"));
        }
        public static IEnumerator DeathLayer(BattleChar battleChar)
        {
            yield return Text(battleChar, OperatorLanguage("DeathLayer"));
        }
        //public static IEnumerator Alpha(BattleChar battleChar)
        //{
        //    yield return Text(battleChar, "α病毒模块");
        //}
        //public static IEnumerator Beta(BattleChar battleChar)
        //{
        //    yield return Text(battleChar, "β病毒模块");
        //}
        //public static IEnumerator Gamma(BattleChar battleChar)
        //{
        //    yield return Text(battleChar, "γ病毒模块");
        //}
        public static IEnumerator VirMove(BattleChar battleChar)
        {
            yield return Text(battleChar, OperatorLanguage("VirMove"));
        }
        public static IEnumerator PainDMG(BattleChar battleChar)
        {
            yield return Text(battleChar, OperatorLanguage("PainDMG"));
        }
        public static IEnumerator InnerSpace(BattleChar battleChar)
        {
            yield return Text(battleChar, OperatorLanguage("InnerSpace"));
        }
        public static IEnumerator LucyVirKill(BattleChar battleChar)
        {
            yield return Text(battleChar, OperatorLanguage("LucyVirKill"));
        }
        public static IEnumerator LucyVirKill_End(BattleChar battleChar)
        {
            yield return Text(battleChar, OperatorLanguage("LucyVirKill_End"));
        }
        public static IEnumerator LucyControl(BattleChar battleChar)
        {
            yield return Text(battleChar, OperatorLanguage("LucyControl"));
        }
        public static IEnumerator LucyBattle(BattleChar battleChar)
        {
            yield return Text(battleChar, OperatorLanguage("LucyBattle"));
        }
        public static IEnumerator LucyBattle1(BattleChar battleChar)
        {
            yield return Text(battleChar, OperatorLanguage("LucyBattle1"));
        }
        public static IEnumerator TimePause(BattleChar battleChar)
        {
            yield return Text(battleChar, OperatorLanguage("TimePause_0"));
            yield return Text(battleChar, OperatorLanguage("TimePause_1"));
        }
        public static IEnumerator Phase5(BattleChar battleChar)
        {
            yield return Text(battleChar, OperatorLanguage("Phase5"));
        }
        public static IEnumerator FinalControl(BattleChar battleChar, int Count = 0)
        {
            switch (Count)
            {
                case 0:
                    yield return Text(battleChar, OperatorLanguage("FinalControl_0"));
                    break;
                case 1:
                case 2:
                    yield return Text(battleChar, OperatorLanguage("FinalControl_1"));
                    break;
                case 3:
                    yield return Text(battleChar, OperatorLanguage("FinalControl_2"));
                    break;
                default:
                    break;
            }
        }
        public static IEnumerator LucyWin(BattleChar battleChar)
        {
            yield return Text(battleChar, OperatorLanguage("LucyWin"));
        }
        private static string OperatorLanguage(string text)
        {
            return ModManager.getModInfo("OperatorBossMod_Remake").localizationInfo.SystemLocalizationUpdate("BattleDia/" + text);    
        }
    }
}

