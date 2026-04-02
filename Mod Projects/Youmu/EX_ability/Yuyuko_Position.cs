using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Youmu
{
    public class Yuyuko_Position
    {
        public BattleChar Enemy;
        public int PosNum;
        public static List<Vector3> Position_List = new List<Vector3>
        {
            new Vector3(5f, 1.5f, -0.5f),
            new Vector3(-5f, 1.5f, -0.5f),
            new Vector3(10f, 2.5f, -1f),
            new Vector3(-10f, 2.5f, -1f),
            new Vector3(14f, 3.5f, -1.5f),
            new Vector3(-14f, 3.5f, -1.5f),
            new Vector3(17f, 4.5f, -2f),
            new Vector3(-17f, 4.5f, -2f)
        };
    }
}
