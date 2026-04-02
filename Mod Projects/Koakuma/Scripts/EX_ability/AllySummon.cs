using ChronoArkMod;
using GameDataEditor;
using Koakuma;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Koakuma
{
    public static class AllySummon
    {
        public static BattleAlly NewGhostBook(this BattleChar user)
        {
            int num = 0;
            foreach (BattleChar battleChar in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (battleChar.Info.KeyData == "Koakuma_GhostBook_Ally" && battleChar.Info.Passive is P_Koakuma_GhostBook p_Koakuma_GhostBook && p_Koakuma_GhostBook.master == user)
                {
                    num++;
                }
            }
            if (num < user.Info.LV)
            {
                return AllySummon.NewAlly(user, "Koakuma_GhostBook_Ally", "S_Koakuma_GhostBook_Ally_P");
            }
            return null;
        }
        public static BattleAlly NewAlly(this BattleChar user, string charKey, string basickSkillKey)
        {
            Character character = new Character();
            GDECharacterData allyData = new GDECharacterData(charKey);
            character.Set_AllyData(allyData);
            bool flag = false;
            try
            {
                if (!basickSkillKey.IsNullOrEmpty())
                {
                    character.BasicSkill = new CharInfoSkillData(basickSkillKey);
                }
                else
                {
                    character.BasicSkill = new CharInfoSkillData("S_Koakuma_GhostBook_Ally_P");
                    flag = true;
                }
            }
            catch
            {
            }
            BattleAlly battleAlly = BattleSystem.instance.CreatTempAlly(character);
            if (battleAlly.BasicSkill != null)
            {
                battleAlly.MyBasicSkill.SkillInput(battleAlly.BasicSkill.CloneSkill(Perfect: true));
                battleAlly.BattleBasicskillRefill = battleAlly.BasicSkill.CloneSkill(Perfect: true);
                int num = BattleSystem.instance.AllyTeam.Chars.IndexOf(battleAlly);
                if (num >= 0)
                {
                    BattleSystem.instance.AllyTeam.Skills_Basic = BattleSystem.instance.AllyTeam.Skills_Basic.SetAt(num, battleAlly.BasicSkill.CloneSkill(Perfect: true));
                }
            }
            if (flag)
            {
                battleAlly.MyBasicSkill.InActive = true;
                battleAlly.MyBasicSkill.CoolDownNum = -1;
            }
            battleAlly.Info.Equip.Clear();
            if (battleAlly.Info.Passive is P_Koakuma_GhostBook p_Koakuma_GhostBook)
            {
                p_Koakuma_GhostBook.DollAwake(user);
            }
            (BattleSystem.instance).StartCoroutine(DelaySetPos());
            return battleAlly;
        }
        private static IEnumerator DelaySetPos()
        {
            yield return new WaitForEndOfFrame();
            AllySummon.SetAlliesTransform();
            yield break;
        }
        public static void SetAlliesTransform()
        {
            List<BattleChar> chars = BattleSystem.instance.AllyTeam.Chars;
            if (chars.Count >= 0)
            {
				Transform parent = chars[0].transform.parent;
                int num = parent.Cast<Transform>().Count((Transform child) => child.gameObject.activeSelf);
                if (num >= 0)
                {
                    float num2 = ((num <= 4) ? 1f : (4f / (float)num));
                    parent.localPosition = new Vector3(269f - 1000f * (1f - num2), parent.localPosition.y, parent.localPosition.z);
                    parent.localScale = new Vector3(num2, num2, 1f);
                }
            }
        }
        public static void RemoveAlly(BattleAlly battleAlly)
        {
            int num = BattleSystem.instance.AllyTeam.Chars.IndexOf(battleAlly);
            if (num >= 0)
            {
                BattleSystem.instance.AllyTeam.Chars.RemoveAt(num);
                BattleSystem.instance.AllyTeam.Skills_Basic.RemoveAt(num);
            }
            UnityEngine.Object.Destroy(battleAlly.gameObject);
            BattleSystem.instance.StartCoroutine(AllySummon.DelaySetPos());
        }
        public static T[] SetAt<T>(this T[] arr, int index, T value)
        {
            if (index < 0)
            {
                return arr;
            }
            if (index < arr.Length - 1)
            {
                arr[index] = value;
                return arr;
            }
            T[] array = new T[index + 1];
            Array.Copy(arr, array, arr.Length);
            array[index] = value;
            return array;
        }
        public static void RemoveAt<T>(this T[] arr, int index)
        {
            for (int i = index; i < arr.Length - 1; i++)
            {
                arr[i] = arr[i + 1];
            }
            arr[arr.Length - 1] = default(T);
        }
    }
}
