using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koakuma
{
    public class BV_Koakuma_Boss
    {
        public BattleChar MainBoss { get; set; }
        public Dictionary<int, bool> PassiveList = new Dictionary<int, bool>()
        {
            {0, false},
            {1, false},
            {2, false},
            {3, false},
            {4, false},
            {5, false},
            {6, false},
            {7, false},
        };
        public Dictionary<string, int> BuffStat = new Dictionary<string, int>()
        {
            {"atk", 0},
            {"reg", 0},
            {"pen", 0},
            {"hit", 0},
            {"cri", 0},
            {"crigetdmg", 0},
            {"crihit", 0},
            {"cridmg", 0},
            {"criheal", 0},
            {"dod", 0},
            {"def", 0},
            {"dmgtaken", 0},
            {"healtaken", 0},
            {"hit_debuff", 0},
            {"res_debuff", 0},
        };
        public bool BookAdd = false;
        public int Healed_Count = 0;
        public BV_Koakuma_Boss()
        {
            foreach (BattleChar battleChar in BattleSystem.instance.EnemyList)
            {
                if (battleChar.BuffFind("B_Koakuma_Boss_0"))
                {
                    MainBoss = battleChar;
                    break;
                }
            }
            PassiveList = new Dictionary<int, bool>()
            {
                {0, false},
                {1, false},
                {2, false},
                {3, false},
                {4, false},
                {5, false},
                {6, false},
                {7, false},
            };
            BuffStat = new Dictionary<string, int>()
            {
                {"atk", 0},
                {"reg", 0},
                {"pen", 0},
                {"hit", 0},
                {"cri", 0},
                {"crigetdmg", 0},
                {"crihit", 0},
                {"cridmg", 0},
                {"criheal", 0},
                {"dod", 0},
                {"def", 0},
                {"dmgtaken", 0},
                {"healtaken", 0},
                {"hit_debuff", 0},
                {"res_debuff", 0},
            };
            BookAdd = false;
            Healed_Count = 0;
        }
        public int BuffEffect_Num(BattleChar battleChar)
        {
            if (battleChar == null)
            {
                return 1;
            }
            return (5 * battleChar.GetStat.maxhp - 4 * battleChar.HP) / battleChar.GetStat.maxhp;
        }
        public void Passive_Clear()
        {
            for (int i = 0; i < 8; i++)
            {
                PassiveList[i] = false;
            }
        }
    }
}
