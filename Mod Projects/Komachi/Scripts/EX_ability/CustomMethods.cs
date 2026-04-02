using ChronoArkMod;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.SocialPlatforms;

namespace Komachi
{
    public static class CustomMethods
    {
        public static string Komachi_Localization(string name)
        {
            return ModManager.getModInfo("Komachi").localizationInfo.SystemLocalizationUpdate(name);
        }
        public static Buff BuffAdd_Komachi(this BattleChar BuffTaker, BattleChar UseState, bool hide = false,
          int PlusTagPer = 0, bool debuffnonuser = false, int RemainTime = -1, bool StringHide = false)
        {
            List<string> BuffList = new List<string>()
            {
                "B_Komachi_P_T_0", "B_Komachi_P_T_1",
                "B_Komachi_P_T_2", "B_Komachi_P_T_3"
            };
            List<string> BuffList1 = new List<string>()
            {
                "B_Komachi_P_T_0", "B_Komachi_P_T_1",
                "B_Komachi_P_T_2", "B_Komachi_P_T_3"
            };
            for (int i = 0; i < 4; i++)
            {
                if (BuffTaker.BuffFind(BuffList1[i]))
                {
                    BuffList1.RemoveAt(i);
                }
            }
            if (BuffList1.Count > 0)
            {
                return BuffTaker.BuffAdd(BuffList1.Random<string>(UseState.GetRandomClass().Main), UseState, hide, PlusTagPer, debuffnonuser, RemainTime, StringHide);
            }
            else
            {
                return BuffTaker.BuffAdd(BuffList.Random<string>(UseState.GetRandomClass().Main), UseState, hide, PlusTagPer, debuffnonuser, RemainTime, StringHide);
            }
        }
    }
}
