using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Komachi
{
    public class BV_Komachi_Distance : IP_TurnEnd
    {
        public BV_Komachi_Distance()
        {
            //this.StatList.Clear();
            this.Distance_Front = 0;
            this.Distance_Back = 0;
            this.Distance_Ex.Clear();
            this.Distance_ExceptSkill_Keyid.Clear();
            this.Distance_ExceptSkill_Name.Clear();
        }
        public bool Distance_Check(int front, int back)
        {
            bool ex_distance = false;
            foreach (int num in Distance_Ex)
            {
                if (num >= front && num <= back)
                {
                    ex_distance = true;
                    break;
                }
            }
            return (Distance_Back >= front && Distance_Front <= back) || ex_distance;
        }
        public string Distance_Count()
        {
            string distance = "";
            List<int> distance_num = new List<int>();
            //distance_num.Sort();
            //if (Distance_Front == Distance_Back)
            //{
            //    if (!distance_num.Contains(Distance_Front))
            //    {
            //        distance_num.Add(Distance_Front);
            //    }
            //    distance_num.Sort();
            //    //distance = Distance_Front.ToString();
            //}
            //else
            //{
            for (int i = Distance_Front; i <= Distance_Back; i++)
            {
                //Debug.Log(i);
                distance_num.Add(i);
            }
            foreach (int num in Distance_Ex)
            {
                if (!distance_num.Contains(num))
                {
                    distance_num.Add(num);
                }
            }
            foreach (int num in Distance_TurnEx)
            {
                if (!distance_num.Contains(num))
                {
                    distance_num.Add(num);
                }
            }
            distance_num.Sort();
            //if (Distance_Saved != distance_num)
            //{
                //Debug.Log(distance_num.Count);
            if (distance_num.Count > 1)
            {
                distance += distance_num[0].ToString();
                bool iscontinue = false;
                for (int i = 0; i < distance_num.Count - 1; i++)
                {
                    int num1 = distance_num[i];
                    int num2 = distance_num[i + 1];
                    if (num1 == num2 - 1)
                    {
                        iscontinue = true;
                        if (i + 2 < distance_num.Count)
                        {
                            continue;
                        }
                        else
                        {
                            distance += "-" + num2.ToString();
                        }
                    }
                    else
                    {
                        if (iscontinue)
                        {
                            distance += "-" + num1.ToString();
                        }
                        distance += "," + num2.ToString();
                    }
                }
            }
            else
            {
                distance = distance_num[0].ToString();
            }
            //Distance_LastNum = distance;
            return distance;
            //}
            //else
            //{
            //    return Distance_LastNum;
            //}
            //distance = Distance_Front.ToString() + "-" + Distance_Back.ToString();
            //}
        }
        public int Distance_Max()
        {
            if (Distance_Ex.Count > 0)
            {
                return Math.Max(Distance_Back, Distance_Ex.Max());
            }
            else
            {
                return Distance_Back;
            }
        }
        public void TurnEnd()
        {
            Distance_TurnEx.Clear();
        }
        public int Distance_Front = 0;
        public int Distance_Back = 0;
        public bool Distance_Change = false;
        public List<int> Distance_Ex = new List<int>();
        public List<int> Distance_TurnEx = new List<int>();
        public List<string> Distance_ExceptSkill_Keyid = new List<string>();
        public List<string> Distance_ExceptSkill_Name = new List<string>();
    }
}
