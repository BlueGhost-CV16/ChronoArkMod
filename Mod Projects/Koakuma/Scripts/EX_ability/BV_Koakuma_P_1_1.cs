using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koakuma
{
    public class BV_Koakuma_P_1_1
    {
        public BV_Koakuma_P_1_1()
        {
            this.StatList.Clear();
            this.MaxStat = new Stat();
        }
        public Stat UpdateStat(BattleChar MainChar)
        {
            StatRecord(MainChar);
            if (MainChar.Info.Ally)
            {
                return MaxStat - StatList[MainChar];
            }
            else
            {
                Stat stat = new Stat();
                return stat;
            }
        }
        public void StatRecord(BattleChar MainChar)
        {
            if (StatList.ContainsKey(MainChar))
            {
                StatList[MainChar] = MainChar.GetStat_Koakuma("B_Koakuma_P_1_1");
            }
            else
            {
                this.StatList.Add(MainChar, MainChar.GetStat_Koakuma("B_Koakuma_P_1_1"));
            }
            MaxStatUpdate();
        }
        public void MaxStatUpdate()
        {
            foreach (var item in this.StatList)
            {
                MaxStat = CustomMethods.Stat_Max(MaxStat, item.Value);
            }
        }
        public void RemoveStat(BattleChar MainChar)
        {
            if (StatList.ContainsKey(MainChar))
            {
                StatList.Remove(MainChar);
            }
        }
        public Dictionary<BattleChar, Stat> StatList = new Dictionary<BattleChar, Stat>();
        public Stat MaxStat;
    }
}
