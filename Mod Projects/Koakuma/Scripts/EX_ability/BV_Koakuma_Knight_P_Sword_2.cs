using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koakuma
{
    public class BV_Koakuma_Knight_P_Sword_2
    {
        public BV_Koakuma_Knight_P_Sword_2()
        {
            this.magic = false;
            this.hit_count = 0;
        }
        public void Clear()
        {
            this.magic = false;
            this.hit_count = 0;
        }
        public bool magic;
        public int hit_count;
    }
}
