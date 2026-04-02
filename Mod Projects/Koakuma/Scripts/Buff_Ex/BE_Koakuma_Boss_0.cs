using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Koakuma
{
    public class BE_Koakuma_Boss_0 : Buff_Ex
    {
        public override void BuffStat()
        {
            base.BuffStat();
            if (this.MainBuff != null)
            {
                this.PlusStat = Stat.Statmultiplication(this.MainBuff.PlusStat, -0.5f);
                this.PlusPerStat = PerStat.Statmultiplication(this.MainBuff.PlusPerStat, -0.5f);
            }
        }
    }
}
