using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AkiSister
{
    public class B_AkiSizuha_Boss_2_T : Buff
    {
        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.PlusStat.HEALTaken = -25f;
        }
    }
}
